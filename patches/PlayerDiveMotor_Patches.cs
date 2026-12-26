using System;
using HarmonyLib;
using Playful.Events;
using Playful.SuperLucky.Gameplay.Burrow;
using Playful.SuperLucky.Gameplay.Interactables;
using Playful.SuperLucky.Gameplay.Motors.Player;
using Playful.SuperLucky.Gameplay.Player;
using Playful.SuperLucky.Interactions;
using Playful.SuperLucky.Records;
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
            return false;
        
        var burrowInteractable = collider.FindComponentUpwards<BurrowInteractable>(true);
        var nPCElement = collider.FindComponentUpwards<NPCElement>(true);
        var surfaceModifier = collider.FindComponentUpwards<SurfaceModifier>(true);
        var platformBounce = collider.FindComponentUpwards<PlatformBounce>(true);
        var funBalloon = collider.FindComponentUpwards<FunBalloon>(true);
        var foxHole = collider.FindComponentUpwards<FoxHole>(true);
        var foxHoleBlocked = foxHole == null || (foxHole != null && (foxHole.OnlyTriggersOnJump || !foxHole.CanBeEntered || foxHole.PreventDiveEntry));
        var allBlocked = false;
        var canBurrow = surfaceModifier != null && surfaceModifier.IsBurrowable() && player._burrowMotor._burrowEnabled;
        if (canBurrow)
            player.Collider.SendEvent(new BurrowStateEvent(__instance, BurrowStateEvent.BurrowStateEventType.BeginBurrow));
        else 
            allBlocked = !canBurrow && nPCElement == null && burrowInteractable == null && platformBounce == null && funBalloon == null && foxHoleBlocked;
                
        if (nPCElement != null)
            player.Events.SendEvent(new BounceInteractionEvent(__instance, Vector3.up * PlayerController.CalculateJumpSpeed(3f), false, PlayerJumpType.CreatureBounce));
        
        if (burrowInteractable != null)
            burrowInteractable.TryBurrowDiveInteract(player);

        if (platformBounce != null)
        {
            var eventObject = new CollisionInteractionEvent(__instance, collider, normal, false);
            collider.transform.SendEvent(eventObject);
            return false;
        }

        if (foxHole != null && foxHole.CanBeEntered && !foxHole.OnlyTriggersOnJump && !foxHole.PreventDiveEntry)
        {
            foxHole.DoEnter();
            return false;
        }

        if (normal.y < 0.4f)
        {
            var recordRootComponent = collider.FindFirstComponentsUpwards<RecordRootComponent>(1);
            if (recordRootComponent == null || string.Compare(recordRootComponent.ObjectTypeID, "wooden_crate", StringComparison.OrdinalIgnoreCase) != 0)
                player.BurrowDiveBounce(normal);
        }
        
        if (!allBlocked)
            return false;
        
        var isBurrowable = surfaceModifier != null && surfaceModifier.IsBurrowable();
        if (isBurrowable)
        {
            player._burrowMotor.DoDefaultBurrowBumpFeedback(player.transform.position, true);
            player.BeginBurrowBump(false);
            player.BurrowDiveBounce(Vector3.up, false);
            if (player.ControllerState == PlayerControllerState.Diving)
                player.SetDesiredControllerState(PlayerControllerState.Default);
        }
        else if (player.GetXZVelocity().sqrMagnitude <= 2f || !player.SetDesiredControllerState(PlayerControllerState.Sliding))
            player.BurrowDiveBounce(Vector3.up);
        return false;
    }
}