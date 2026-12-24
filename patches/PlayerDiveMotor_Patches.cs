using HarmonyLib;
using Playful.SuperLucky.Gameplay.Motors.Player;
using Playful.SuperLucky.Gameplay.Player;
using UnityEngine;

namespace NewSuperLuckysTale_APClient.patches;

[HarmonyPatch(typeof(PlayerDiveMotor))]
public class PlayerDiveMotor_Patches
{
    [HarmonyPatch(nameof(PlayerDiveMotor.CheckForBurrowDiveBounce))]
    [HarmonyPrefix]
    public static bool CheckForBurrowDiveBounce_Prefix(PlayerDiveMotor __instance, Collider collider, Vector3 normal)
    {
        var player = __instance.Controller;
        if (player == null || !player.IsBurrowDiving)
            return true;
        if (player._burrowMotor == null || player._burrowMotor._burrowEnabled)
            return true;
        if (normal.y < 0.4f)
            return true;
        var surface = collider.FindComponentUpwards<SurfaceModifier>(true);
        if (surface == null)
            return true;
        player._burrowMotor.DoDefaultBurrowBumpFeedback(player.transform.position, true);
        player.BeginBurrowBump(false);
        player.BurrowDiveBounce(Vector3.up, false);
        if (player.ControllerState == PlayerControllerState.Diving)
            player.SetDesiredControllerState(PlayerControllerState.Default);
        return false;
    }
}