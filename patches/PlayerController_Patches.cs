using HarmonyLib;
using Playful.SuperLucky.Gameplay.Player;

namespace NewSuperLuckysTale_APClient.patches;

[HarmonyPatch(typeof(PlayerController))]
public class PlayerController_Patches
{
    [HarmonyPatch(nameof(PlayerController.LoseLifeAndReset))]
    [HarmonyPrefix]
    public static void LoseLifeAndReset_Prefix(PlayerController __instance)
    {
        if (!ArchipelagoHandler.Instance.isDyingToDeathLink)
            ArchipelagoHandler.Instance.SendDeathLink();
    }
}