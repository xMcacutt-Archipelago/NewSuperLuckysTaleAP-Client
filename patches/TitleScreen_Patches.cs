using HarmonyLib;
using Playful.SuperLucky.Records;
using Playful.SuperLucky.UserManagement;
using Playful.Unity.Storage;
using UnityEngine;
using UnityStandardAssets.ImageEffects;

namespace NewSuperLuckysTale_APClient.patches;

[HarmonyPatch(typeof(TitleScreen))]
public class TitleScreen_Patches
{
    [HarmonyPatch(nameof(TitleScreen.Initialize))]
    [HarmonyPrefix]
    private static bool Initialize(TitleScreen __instance)
    {
        __instance._visibleUiState = TitleScreen.VisibleUiState.Invalid;
        var main = Camera.main;
        if (main != null)
        {
            var gameObject = ResourceLoader.Load<GameObject>("Prefabs/Camera/AntialisingSettings");
            if (gameObject != null)
            {
                var component = gameObject.GetComponent<Antialiasing>();
                HelperFunctions.CopyComponent(component, main.gameObject);
            }
        }
        foreach (var list in __instance._menuLists)
            list.SetActive(false);
        
        __instance.ChangeUiState(TitleScreen.VisibleUiState.NewProfile);
        __instance.ChangeActivePreview(TitleScreen.ActivePreview.Lucky);
        return false;
    }
}