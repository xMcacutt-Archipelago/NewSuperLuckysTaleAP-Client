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
    
    [HarmonyPatch(nameof(PlayerController.Update))]
    [HarmonyPostfix]
    public static void Update_Postfix(PlayerController __instance)
    {
        __instance.DoubleJumpEnabled = 
            __instance.DoubleJumpEnabled && SaveDataHandler.Data.CanDoubleJump;
        __instance._burrowMotor._burrowEnabled =
            __instance._burrowMotor._burrowEnabled && SaveDataHandler.Data.CanBurrow;
        __instance.TailSwipeEnabled =
            __instance.TailSwipeEnabled && SaveDataHandler.Data.CanSpin;
    }
    
    [HarmonyPatch(nameof(PlayerController.CanBeginBurrowDiving), MethodType.Getter)]
    [HarmonyPrefix]
    public static bool CanBeginBurrowDiving_Prefix(ref bool __result)
    {
        if (SaveDataHandler.Data.CanBurrow)
            return true;
        __result = false;
        return false;
    }
}