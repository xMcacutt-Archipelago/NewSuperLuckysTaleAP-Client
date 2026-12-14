using System;
using HarmonyLib;
using Playful.SuperLucky.QuestSystem;
using UnityEngine;

namespace NewSuperLuckysTale_APClient.patches;

[HarmonyPatch(typeof(Blackboard))]
public class Blackboard_Patches
{
    [HarmonyPatch(nameof(Blackboard.IsBoolTrue))]
    [HarmonyPostfix]
    public static void IsBoolTrue_Prefix(Blackboard __instance, ref bool __result, string key)
    {
        //Logger.LogWarning("IsBTrue KEY: " + key + " => " + __result);
    }

    private static void HandleSetBool(string key, bool state)
    {
        //Logger.LogWarning("SetBool KEY: " + key + " => " + state);
        if (state == false)
            return;
        var levelData = Levels.GetFoxingtonData(key);
        if (levelData == null)
            return;
        var locId = 0x200 + levelData.LevelLocationIndex * 0x2;
        if (key.StartsWith("HotDog"))
            locId += 1;
        if (locId == 0x21E)
        {
            SaveDataHandler.Data.BossesBeaten.Add(Hub.Foxington);
            SaveDataHandler.Save();
        }
        ArchipelagoHandler.Instance.CheckLocation(locId);
    }
    
    [HarmonyPatch(nameof(Blackboard.SetBool), typeof(string), typeof(bool), typeof(string))]
    [HarmonyPrefix]
    public static void SetBool1_Prefix(Blackboard __instance, string key, bool state, string meta) 
        => HandleSetBool(key, state);

    [HarmonyPatch(nameof(Blackboard.SetBool), typeof(string), typeof(bool), typeof(Component))]
    [HarmonyPostfix]
    public static void SetBool2_Prefix(Blackboard __instance, string key, bool state, Component source) 
        => HandleSetBool(key, state);
}