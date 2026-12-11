using HarmonyLib;
using Playful.SuperLucky.Ui;
using Playful.SuperLucky.WorldMap;
using Playful.Unity.Config;

namespace NewSuperLuckysTale_APClient.patches;

[HarmonyPatch(typeof(UiShamrockDisplay))]
public class UiShamrockDisplay_Patches
{
    [HarmonyPatch(nameof(UiShamrockDisplay.UpdateText))]
    [HarmonyPrefix]
    public static bool UpdateText_Prefix(UiShamrockDisplay __instance)
    {
        var worldMapManager = TypeRegistry.Resolve<IWorldMapManager>();
        if (worldMapManager == null)
            return false;
        
        if (UiShamrockDisplay._customCountOverride != null)
        {
            if (__instance._customHubIcon != null && !__instance._customHubIcon.activeSelf)
                __instance._customHubIcon.SetActive(true);
            if (__instance._normalHubIcon != null && __instance._normalHubIcon.activeSelf)
                __instance._normalHubIcon.SetActive(false);
        }
        else
        {
            if (__instance._normalHubIcon != null && !__instance._normalHubIcon.activeSelf)
                __instance._normalHubIcon.SetActive(true);
            if (__instance._customHubIcon != null && __instance._customHubIcon.activeSelf)
                __instance._customHubIcon.SetActive(false);
        }

        var levelId = worldMapManager.GetCurrentLevelId();
        var hubData = Levels.GetHubData(levelId);
        if (hubData == null)
            return false;
        
        if (hubData.Hub == Hub.Foxington)
            __instance._totalText.text = SaveDataHandler.Data.Medals.ToString();
        else
            __instance._totalText.text = SaveDataHandler.Data.Clovers.ToString();
        
        return false;
    }

    [HarmonyPatch(nameof(UiShamrockDisplay.UpdateTextForChapter))]
    [HarmonyPrefix]
    public static bool UpdateTextForChapter_Prefix(UiShamrockDisplay __instance, string chapterName)
    {
        __instance._chapterName = chapterName;
        var hubData = Levels.GetHubData(chapterName);
        if (hubData == null)
            return false;
        
        if (hubData.Hub == Hub.Foxington)
            __instance._totalText.text = SaveDataHandler.Data.Medals.ToString();
        else
            __instance._totalText.text = SaveDataHandler.Data.Clovers.ToString();
        return false;
    }
}