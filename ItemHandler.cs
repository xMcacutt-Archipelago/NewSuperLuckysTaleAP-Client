using System.Collections.Generic;
using System.Linq;
using Archipelago.MultiClient.Net.Models;
using HarmonyLib;
using Playful.SuperLucky.Gameplay.Character;
using Playful.SuperLucky.Gameplay.Player;
using Playful.SuperLucky.Records;
using Playful.SuperLucky.Ui;
using UnityEngine;

namespace NewSuperLuckysTale_APClient;

public class ItemWrapper(int index, ItemInfo info)
{
    public readonly int Index = index;
    public readonly ItemInfo Info = info;
}

public enum NSLTItem
{
    Page = 0x1,
    Medal = 0x2,
    Health = 0x301,
    DoubleJump = 0x200,
    Burrow = 0x201,
    Dive = 0x202,
    Spin = 0x203,
    ExtraLife = 0x302,
    ChipFoxHoles = 0x310,
    LydFoxHoles = 0x311,
}

public class ItemHandler : MonoBehaviour
{
    private readonly Queue<ItemWrapper> _cachedItems = new();
    private readonly object _lock = new();
    
    public void Reset() => _cachedItems.Clear();
    
    public void EnqueueItem(int itemIndex, ItemInfo item) => _cachedItems.Enqueue(new ItemWrapper(itemIndex, item));

    private bool TryDequeue(out ItemWrapper? item)
    {
        lock (_lock)
        {
            if (_cachedItems.Count > 0)
            {
                item = _cachedItems.Dequeue();
                return true;
            }
        }
        item = null;
        return false;
    }
    
    private bool IsReady()
    {
        return ArchipelagoHandler.Instance.IsConnected;
    }
    
    void Update()
    {
        while (IsReady() && TryDequeue(out var item))
            HandleItem(item!.Index, item.Info);
    }

    private void UpdateDoors()
    {
        if (HubDoorsManager.Instance?.Doors?.Any(d => d == null) ?? true)
            return;
        HubDoorsManager.Instance.UpdateDoors();
    }

    private void AddHealth(int amount)
    {
        var characterHealth = PlayerController.Instance?.GetComponent<CharacterHealth>();
        if (characterHealth == null)
            return;
        characterHealth.AddHealth(1);
    }

    private void HandleItem(int index, ItemInfo item)
    {
        if (index < SaveDataHandler.Data.ItemIndex)
        {
            APConsole.Instance.DebugLog($"Item {index} already processed (current: {SaveDataHandler.Data.ItemIndex})");
            return;
        }
        
        switch (item.ItemId)
        {
            case (int)NSLTItem.Page:
                SaveDataHandler.Data.Clovers++;
                UiShamrockDisplay.Instance?.UpdateText();
                UpdateDoors();
                break;
            case (int)NSLTItem.Medal:
                SaveDataHandler.Data.Medals++;
                UiShamrockDisplay.Instance?.UpdateText();
                UpdateDoors();
                break;
            case > 0x100 and < 0x151: // Level Unlocks
                SaveDataHandler.Data.LevelUnlocks.Add((LevelUnlockItem)item.ItemId);
                UpdateDoors();
                break;
            case > 0x150 and < 0x160: // Fox-Hole Unlocks
                SaveDataHandler.Data.FoxHoleUnlocks.Add((Hub)(item.ItemId - 0x151));
                UpdateDoors();
                break;
            case (int)NSLTItem.DoubleJump:
                SaveDataHandler.Data.CanDoubleJump = true;
                if (PlayerController.Instance != null)
                    PlayerController.Instance.DoubleJumpEnabled = true;
                break;
            case (int)NSLTItem.Burrow:
                SaveDataHandler.Data.CanBurrow = true;
                if (PlayerController.Instance != null && PlayerController.Instance._burrowMotor != null)
                    PlayerController.Instance._burrowMotor._burrowEnabled = true;
                break;
            case (int)NSLTItem.Dive:
                SaveDataHandler.Data.CanDive = true;
                break;
            case (int)NSLTItem.Spin:
                SaveDataHandler.Data.CanSpin = true;
                if (PlayerController.Instance != null)
                    PlayerController.Instance.TailSwipeEnabled = true;
                break;
            case (int)NSLTItem.Health:
                AddHealth(1);
                break;
            case (int)NSLTItem.ExtraLife:
                SuperLuckyRecordManager.Instance.ProfileStats.TotalLives.Increment(1);
                var instance = PlayerController.Instance;
                if (instance != null)
                    instance.PlayEffect("Vox_1upCollect", true);
                var uiTransform = UniqueTag.GetTransform("ui_lives");
                if (uiTransform != null)
                    Effect.Play("Player/Level_Up_03", null, transform.position);
                if (UIPlayerHover.Instance != null)
                    UIPlayerHover.Instance.ShowNewLife();
                AddHealth(3);
                break;
            case (int)NSLTItem.ChipFoxHoles:
                SaveDataHandler.Data.FoxingtonUnlocks.Add(NSLTItem.ChipFoxHoles);
                UpdateDoors();
                break;
            case (int)NSLTItem.LydFoxHoles:
                SaveDataHandler.Data.FoxingtonUnlocks.Add(NSLTItem.LydFoxHoles);
                UpdateDoors();
                break;
            default:
                Logger.LogWarning($"Unknown item: {item.ItemId} ({item.ItemName})");
                break;
        }

        PluginMain.LevelOverlay.Rebuild();
        SaveDataHandler.Data.ItemIndex++;
        SaveDataHandler.Save();
    }
}
