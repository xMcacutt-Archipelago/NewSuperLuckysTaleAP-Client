using System.IO;
using HarmonyLib;
using Playful.SuperLucky.Global;
using Playful.SuperLucky.Ui;

namespace NewSuperLuckysTale_APClient.patches;

[HarmonyPatch(typeof(GameConfiguration))]
public class GameConfiguration_Patches
{
    [HarmonyPatch(nameof(GameConfiguration.CalculateStandaloneBaseFilePath))]
    [HarmonyPostfix]
    public static void CalculateStandaloneBaseFilePath_Postfix(GameConfiguration __instance, ref string __result)
    {
        Logger.LogError(__result);
        var apFolder = Path.Combine(__result, "Archipelago");
        if (!Directory.Exists(apFolder))
            Directory.CreateDirectory(apFolder);
    }
    
    [HarmonyPatch(nameof(GameConfiguration.CheckIsFreshStart))]
    [HarmonyPostfix]
    private static void CheckIsFreshStart(ref bool __result)
    {
        if (GameConfiguration.IsHubScene(CheckpointManager.ActiveLevelName))
            return;
        __result = false;
    }
}