using System.Collections.Generic;
using HarmonyLib;
using Playful.Unity.Events;
using UnityEngine;

namespace NewSuperLuckysTale_APClient.patches;

[HarmonyPatch(typeof(SharedTrigger))]
public class SharedTrigger_Patches
{
    private static Dictionary<string, int> tickets = new Dictionary<string, int>
    {
        { "HighStriker_TicketCollected", 0 },
        { "FortuneTeller_TicketCollected", 1 },
        { "Ticket_BumperCar_Collected", 2 },
        { "ChickenRace_TicketCollected", 3 },
        { "ShootingGallery_TicketCollected", 4 },
        { "Arena_TicketCollected", 5 },
        { "WhackAMole_TicketCollected", 6 },
    };
    
    [HarmonyPatch(nameof(SharedTrigger.Send), typeof(Component), typeof(string), typeof(GameObject), typeof(ClockworkTriggerType))]
    [HarmonyPrefix]
    public static void Send_Prefix(Component source, string triggerName, GameObject context, ClockworkTriggerType triggerType = ClockworkTriggerType.Manual)
    {
        if (!source.gameObject.name.StartsWith("CarnivalTicket_CarnivalCourt") || !tickets.TryGetValue(triggerName, out var ticketIndex))
            return;
        ArchipelagoHandler.Instance.CheckLocation(0x230 + ticketIndex);
    }
}