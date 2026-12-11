using System;
using BepInEx;
using HarmonyLib;
using Playful.SuperLucky.Global;
using Playful.SuperLucky.Records;
using Playful.SuperLucky.Ui;
using Playful.SuperLucky.UnlockTracking;

namespace NewSuperLuckysTale_APClient.patches;

[HarmonyPatch(typeof(UILoadLevelOnClick))]
public class UILoadLevelOnClick_Patches
{
    private static bool connecting => !ArchipelagoHandler.Instance.connectionFinished;
    private static UILoadLevelOnClick _instance;
    
    // Allows all hubs to be accessible from start
    [HarmonyPatch(nameof(UILoadLevelOnClick.UpdateUnlockStatus))]
    [HarmonyPrefix]
    public static bool UpdateUnlockStatus(UILoadLevelOnClick __instance, ref UnlockableContentManager.UnlockResult __result)
    {
        if (!__instance._useSavedHub || !(SuperLuckyRecordManager.Instance != null))
        {
            __result = UnlockableContentManager.Instance.GetUnlockStatus(__instance._levelName);
            PluginMain.logger.LogWarning(__instance._levelName);
            return false;
        }
        var levelName = SuperLuckyRecordManager.Instance.ProfileStats.LastVisitedHub.GetValue();
        __instance._levelName = string.IsNullOrEmpty(levelName) ? "Chapter01_Hub_Skyworld" : levelName;
        PluginMain.logger.LogWarning(__instance._levelName);
        __result = default;
        return false;
    }
    
    [HarmonyPatch(nameof(UILoadLevelOnClick.OnClick))]
    [HarmonyPrefix]
    public static bool OnClick(UILoadLevelOnClick __instance)
    {
        if (string.Compare(GameScenesInterface.InternalLevelName, "TitleScreen", StringComparison.OrdinalIgnoreCase) != 0)
            return true;

        if (!ArchipelagoHandler.Instance.IsConnected)
        {
            if (connecting)
            {
                APConsole.Instance.Log("Already connecting, please wait...");
                return false;
            }
            PluginMain.ReloadConfig();
            var server = PluginMain.Server.Value;
            var slot = PluginMain.Slot.Value;
            var password = PluginMain.Password.Value;
            if (server.IsNullOrWhiteSpace() || slot.IsNullOrWhiteSpace())
            {
                APConsole.Instance.Log("Please enter the connection info in BepinEx/config/nslt_archipelago.cfg");
                APConsole.Instance.Log("You can retry without reloading the game once saved!");
            }

            _instance = __instance;
            ArchipelagoHandler.Instance.OnConnected += OnConnected;
            ArchipelagoHandler.Instance.OnConnectionFailed += OnConnectionFailed;
            ArchipelagoHandler.Instance.CreateSession(server, slot, password);
            APConsole.Instance.Log("Connecting...");
            try
            {
                ArchipelagoHandler.Instance.Connect();
            }
            catch (Exception e)
            {
                PluginMain.logger.LogError(e.Message);
                PluginMain.logger.LogError(e.StackTrace);
                ArchipelagoHandler.Instance.connectionFinished = true;
                ArchipelagoHandler.Instance.connectionSucceeded = false;
                APConsole.Instance.Log($"<color=#FC8686>Error: {e.Message}</color>");
                APConsole.Instance.Log("Error connecting, please check the logs");
                if (ArchipelagoHandler.Instance.IsConnected)
                    ArchipelagoHandler.Instance.Disconnect();
            }
            return false;
        }

        GameConfiguration.Instance.LoadStorage();
        BlackboardHelper.SetDefaults();
        var levelName = SuperLuckyRecordManager.Instance.ProfileStats.LastVisitedHub.GetValue();
        // PluginMain.logger.LogWarning($"Last Saved Hub: {levelName}");
        __instance._useSavedHub = true;
        __instance._levelName = string.IsNullOrEmpty(levelName) ? "Chapter01_Hub_Skyworld" : levelName;
        __instance.OnConfirm();
        return false;
    }

    private static void OnConnectionFailed(string errorMessage)
    {
        ArchipelagoHandler.Instance.OnConnectionFailed -= OnConnectionFailed;
        APConsole.Instance.Log(errorMessage);
    }

    private static void OnConnected(string seed, string slotData)
    {
        ArchipelagoHandler.Instance.OnConnected -= OnConnected;
        SaveDataHandler.Load();
        _instance.OnClick();
    }

}