using HarmonyLib;
using Playful.SuperLucky.Input;
using Playful.Unity.Bink;

namespace NewSuperLuckysTale_APClient.patches;

[HarmonyPatch(typeof(BinkUnityCinematic))]
public class BinkUnityCinematic_Patches
{
    [HarmonyPatch(nameof(BinkUnityCinematic.Awake))]
    [HarmonyPrefix]
    public static void Awake(BinkUnityCinematic __instance)
    {
        if (__instance._nextLevelToLoad == "SC_GatheringGolems_01")
            __instance._nextLevelToLoad = "Chapter01_Hub_Skyworld";
    }
    
    [HarmonyPatch(nameof(BinkUnityCinematic.Update))]
    [HarmonyPrefix]
    public static bool Update(BinkUnityCinematic __instance)
    {
        if (!__instance.IsPlaying() || !GlobalInputManager.IsProgressKeyDown) 
            return true;
        __instance.StopBink();
        __instance.PlayNextFile();
        return false;
    }
}