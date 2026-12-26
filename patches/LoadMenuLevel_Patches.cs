using HarmonyLib;
using Playful.SuperLucky.Sequences;

namespace NewSuperLuckysTale_APClient.patches;

[HarmonyPatch(typeof(LoadMenuLevel))]
public class LoadMenuLevel_Patches
{
    // Foxington Level Completion
    [HarmonyPatch(nameof(LoadMenuLevel.GetMenuLevelName))]
    [HarmonyPrefix]
    public static void GetMenuLevelName_Prefix(LoadMenuLevel __instance, ref string __result)
    {
        if (__instance._menuType == LoadMenuLevel.MenuType.LoginScreen || __instance._isLevelCompletion)
            return;
        if (CheckpointManager.GetActiveHubLevelInfo().Scene != "Chapter06_Hub_Foxington")
            return;
        var level = Levels.GetFoxingtonData(CheckpointManager.GetActiveLevelInfo().Scene);
        if (level == null)
            return;
        var locId = 0x200 + level.LevelLocationIndex * 0x2;
        if (locId == 0x21E)
        {
            SaveDataHandler.Data.BossesBeaten.Add(Hub.Foxington);
            SaveDataHandler.Save();
        }
        ArchipelagoHandler.Instance.CheckLocation(locId);
    }
    
}