using HarmonyLib;
using Playful.SuperLucky.Gameplay.Burrow;

namespace NewSuperLuckysTale_APClient.patches;

[HarmonyPatch(typeof(BurrowSlam))]
public class BurrowSlam_Patches
{
    [HarmonyPatch(nameof(BurrowSlam.OnBurrowInteraction))]
    [HarmonyPrefix]
    public static bool OnBurrowInteraction(BurrowSlam __instance) => SaveDataHandler.Data.CanDive;
    
    [HarmonyPatch(nameof(BurrowSlam.OnBurrowAttempt))]
    [HarmonyPrefix]
    public static bool OnBurrowAttempt(BurrowSlam __instance) => SaveDataHandler.Data.CanDive;
}