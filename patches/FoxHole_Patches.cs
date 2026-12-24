using HarmonyLib;

namespace NewSuperLuckysTale_APClient.patches;

[HarmonyPatch(typeof(FoxHole))]
public class FoxHole_Patches
{
    [HarmonyPatch(nameof(FoxHole.DoEnter))]
    [HarmonyPrefix]
    public static bool DoEnter_Prefix(FoxHole __instance) 
        => __instance.OnlyTriggersOnJump || SaveDataHandler.Data.CanBurrow || SaveDataHandler.Data.CanDive;
}