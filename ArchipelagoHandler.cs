using Archipelago.MultiClient.Net.BounceFeatures.DeathLink;
using Playful.SuperLucky.Gameplay.Player;
using Playful.SuperLucky.Interactions;

namespace NewSuperLuckysTale_APClient;

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using Archipelago.MultiClient.Net;
using Archipelago.MultiClient.Net.Converters;
using Archipelago.MultiClient.Net.Enums;
using Archipelago.MultiClient.Net.Helpers;
using Archipelago.MultiClient.Net.MessageLog.Messages;
using Archipelago.MultiClient.Net.Models;
using Archipelago.MultiClient.Net.Packets;
using Newtonsoft.Json.Linq;
using UnityEngine;
    
public class ArchipelagoHandler : MonoBehaviour
{
    public static ArchipelagoHandler Instance = null!;
    
    private ArchipelagoSession? _session;

    public DeathLinkService? DeathLink;
    public bool isDyingToDeathLink = false;

    public SlotData? slotData;
    
    public string? Server { get; set; }
    public string? Slot { get; set; }
    public string? Password { get; set; }
    public string? Seed { get; set; }
    public bool IsConnected => _session?.Socket.Connected ?? false;
    public static event Action? OnDisconnect;
    public event Action<string, string>? OnConnected;
    public event Action<string>? OnConnectionFailed;
    public event Action<ScoutedItemInfo>? OnLocationScouted;

    private readonly object _locationsLock = new();
    private readonly Queue<long> _locationsToCheck = new();

    public volatile bool connectionFinished = true;
    public volatile bool connectionSucceeded;
    private readonly bool _queueBreak = false;
    private bool _shouldDisconnect;
    
    private readonly string[] _deathMessages =
    [
        "had a skill issue (died)",
        "got lost in the pungent paths (died)",
        "spun themselves in circles (died)",
        "burrowed too deep (died)",
        "wasn't so lucky (died)",
        "tried one of Tess' inventions (died)",
        "insulted Lady Meowmalade's singing (died)",
        "got canceled on finstagram (died)",
    ];

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Update()
    {
        if (!_shouldDisconnect) 
            return;
        _shouldDisconnect = false;
        Disconnect();
    }

    public bool CreateSession(string server, string slot, string password)
    {
        Server = server;
        Slot = slot;
        Password = password;
        lock (_locationsLock)
            _locationsToCheck.Clear();
        _shouldDisconnect = false;
        connectionSucceeded = false;
        connectionFinished = false;
        try
        {
            _session = ArchipelagoSessionFactory.CreateSession(Server);
        }
        catch (Exception e)
        {
            connectionFinished = true;
            connectionSucceeded = false;
            APConsole.Instance.Log("Error creating session, please check the logs");
            Logger.LogError(e.Message);
            Logger.LogError(e.StackTrace);
            return false;
        }
        _session.MessageLog.OnMessageReceived += OnMessageReceived;
        _session.Socket.ErrorReceived += OnError;
        _session.Socket.SocketClosed += OnSocketClosed;
        _session.Items.ItemReceived += ItemReceived;
        _session.Socket.PacketReceived += OnPacketReceived;
        return true;
    }

    private void OnDestroy()
    {
        Disconnect();
    }

    public void Connect()
    {
        APConsole.Instance.Log($"Logging in to {Server} as {Slot}...");

        LoginResult? result;
        try
        {
            result = _session?.TryConnectAndLogin(
                "New Super Lucky's Tale",
                Slot,
                ItemsHandlingFlags.AllItems,
                new Version(0, 6, 7),
                [],
                password: Password
            );
        }
        catch (Exception e)
        {
            result = new LoginFailure(e.GetBaseException().Message);
        }

        if (result == null)
        {
            Logger.LogError("Login result was null!");
            connectionFinished = true;
            connectionSucceeded = false;
            OnConnectionFailed?.Invoke("Login result was null!");
            return;
        }
        
        if (result.Successful)
        {
            APConsole.Instance.Log($"Successfully connected to {Server}!");
            var successResult = (LoginSuccessful)result;
            Seed = _session!.RoomState.Seed;
            slotData = new SlotData(successResult.SlotData);
            Instance.StartCoroutine(RunCheckQueue());
            DeathLink = _session.CreateDeathLinkService();
            if (slotData.DeathLink)
            {
                DeathLink.EnableDeathLink();
                DeathLink.OnDeathLinkReceived += HandleDeathLink;
            }
            connectionSucceeded = true;
            connectionFinished = true;
            OnConnected?.Invoke(Seed, Slot!);
        }
        else
        {
            var failure = (LoginFailure)result;
            var errorMessage = $"Failed to connect to {Server} with {Slot}.\n" +
            string.Join("\n", failure.Errors.Concat(failure.ErrorCodes.Select(c => c.ToString())).ToArray());
            connectionSucceeded = false;
            connectionFinished = true;
            OnConnectionFailed?.Invoke(errorMessage);
            Logger.LogError(errorMessage);
        }
    }

    public void Disconnect()
    {
        if (_session == null)
            return;
        _session.MessageLog.OnMessageReceived -= OnMessageReceived;
        _session.Socket.ErrorReceived -= OnError;
        _session.Socket.SocketClosed -= OnSocketClosed;
        _session.Items.ItemReceived -= ItemReceived;
        _session.Socket.PacketReceived -= OnPacketReceived;
        //ItemHandler.Instance.Reset();
        //PluginMain.SaveDataHandler?.Reset();
        try
        {
            _session.Socket.Disconnect();
        } catch (Exception e) { Debug.LogWarning($"Error during async disconnect: {e.Message}"); }
        _session = null;
        StopAllCoroutines();
        OnDisconnect?.Invoke();
        APConsole.Instance.Log("Disconnected from Archipelago!");
    }

    private void OnError(Exception exception, string message)
    {
        Logger.LogWarning(exception.Message);
        Logger.LogWarning(exception.StackTrace);
        APConsole.Instance.Log($"Socket Error: {message} - {exception.GetBaseException().Message}");
        if (exception is SocketException)
            _shouldDisconnect = true;
    }

    private void OnSocketClosed(string reason)
    {
        APConsole.Instance.Log($"Connection closed by server: {(string.IsNullOrEmpty(reason) ? "no reason given" : reason)}");
        _shouldDisconnect = true;
    }

    private void ItemReceived(ReceivedItemsHelper helper)
    {
        try
        {
            while (helper.Any())
            {
                var itemIndex = helper.Index;
                var item = helper.DequeueItem();
                PluginMain.ItemHandler.EnqueueItem(itemIndex, item);
            }
        }
        catch (Exception exception)
        {
            APConsole.Instance.Log($"[Item Received ERROR] {exception}");
            throw;
        }
    }

    public void Release()
    {
        _session?.SetGoalAchieved();
        _session?.SetClientState(ArchipelagoClientState.ClientGoal);
    }

    public void CheckLocation(long id)
    {
        //string trace = Environment.StackTrace;
        //Logger.LogInfo($"Checking location {id} from {trace}");
        if (IsLocationChecked(id)) 
            return;
        lock (_locationsLock)
            _locationsToCheck.Enqueue(id);
    }

    public void CheckLocations(long[] ids)
    {
        lock (_locationsLock)
            ids.ToList().ForEach(id => _locationsToCheck.Enqueue(id));
    }

    private IEnumerator RunCheckQueue()
    {
        while (true)
        {
            lock (_locationsLock)
            {
                if (_locationsToCheck.Count != 0)
                {
                    var locationId = _locationsToCheck.Dequeue();
                    _session?.Locations.CompleteLocationChecks(locationId);
                    PluginMain.LevelOverlay.Rebuild();
                }
            }
            if (_queueBreak)
                yield break;
            yield return new WaitForSeconds(0.1f);
        }
    }

    public bool IsLocationChecked(long id)
    {
        return _session?.Locations.AllLocationsChecked.Contains(id) ?? false;
    }

    public int CountLocationsCheckedInRange(long start, long end)
    {
        return _session?.Locations.AllLocationsChecked.Count(loc => loc >= start && loc < end) ?? 0;
    }

    public void UpdateTags(List<string> tags)
    {
        var packet = new ConnectUpdatePacket
        {
            Tags = tags.ToArray(),
            ItemsHandling = ItemsHandlingFlags.AllItems
        };
        _session?.Socket.SendPacket(packet);
    }

    private void OnMessageReceived(LogMessage message)
    {
        if (PluginMain.FilterLog.Value && message is PlayerSpecificLogMessage { IsRelatedToActivePlayer: false }) 
            return;
        
        string messageStr;
        if (message.Parts.Length == 1)
            messageStr = message.Parts[0].Text;
        else
        {
            var builder = new StringBuilder();
            foreach (var part in message.Parts)
                builder.Append($"{part.Text}");
            messageStr = builder.ToString();
        }
        APConsole.Instance.Log(messageStr);
    }

    private void OnPacketReceived(ArchipelagoPacketBase packet)
    {
    }
    
    public void TryScoutLocation(long locationId, bool createHint = false)
    {
        _session?.Locations.ScoutLocationsAsync(
            locationInfoPacket =>
            {
                OnLocationScouted?.Invoke(locationInfoPacket[locationId]);
            }, HintCreationPolicy.CreateAndAnnounceOnce, locationId);
    }
    
    private void HandleDeathLink(DeathLink deathLink)
    {
        if (deathLink.Source == Slot)
            return;
        isDyingToDeathLink = true;
        try
        {
            APConsole.Instance.Log($"{deathLink.Source} {deathLink.Cause}");
            var player = PlayerController.Instance;
            if (player == null || player.IsDead) return;
            player.Kill(DamageType.Bonked, DeathType.Damage);
        }
        finally
        {
            isDyingToDeathLink = false;
        }
    }
    
    public void SendDeathLink()
    {
        if (!slotData?.DeathLink ?? false)
            return;
        var cause = _deathMessages[UnityEngine.Random.Range(0, _deathMessages.Length)];
        var deathLink = new DeathLink(Slot!, cause);
        DeathLink?.SendDeathLink(deathLink);
    }

    public void Reset()
    {
        connectionFinished = true;
        connectionSucceeded = false;
    }
}