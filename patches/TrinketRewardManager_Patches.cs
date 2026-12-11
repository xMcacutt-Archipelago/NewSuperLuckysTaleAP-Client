using HarmonyLib;
using Playful.SuperLucky.Gameplay.Trinkets;

namespace NewSuperLuckysTale_APClient.patches;

[HarmonyPatch(typeof(TrinketRewardManager))]
public class TrinketRewardManager_Patches
{
    [HarmonyPatch(nameof(TrinketRewardManager.OnLuckCollected))]
    [HarmonyPrefix]
    public static void OnLuckCollected_Prefix(Trinket __instance, TrinketRewardData rewardData)
    {
        if (!CheckpointManager.HasInstance)
            return;
        if (!ArchipelagoHandler.Instance.IsConnected)
            return;
        var levelData = Levels.GetLevelData(CheckpointManager.ActiveLevelName);
        if (levelData == null)
        {
            PluginMain.logger.LogWarning($"Level data could not be found for {CheckpointManager.ActiveLevelName}");
            return;
        }
        var luckyLocBase = 0x300 + (int)levelData.Hub * 0x20 + levelData.LevelLocationIndex * 0x5;
        var locId = luckyLocBase + rewardData.TrinketValue;
        ArchipelagoHandler.Instance.CheckLocation(locId);
    }
    
    [HarmonyPatch(nameof(TrinketRewardManager.OnShamrockCollected))]
    [HarmonyPrefix]
    public static void OnShamrockCollected_Prefix(Trinket __instance, TrinketRewardData rewardData)
    {
        if (!CheckpointManager.HasInstance)
            return;
        if (!ArchipelagoHandler.Instance.IsConnected)
            return;
        var levelData = Levels.GetLevelData(CheckpointManager.ActiveLevelName);
        if (levelData == null)
        {
            PluginMain.logger.LogWarning($"Level data could not be found for {CheckpointManager.ActiveLevelName}");
            return;
        }
        var cloverLocBase = 0x100 + (int)levelData.Hub * 0x20 + levelData.LevelLocationIndex * 0x4;
        var locId = cloverLocBase + rewardData.TrinketValue - 1;
        ArchipelagoHandler.Instance.CheckLocation(locId);
    }
}