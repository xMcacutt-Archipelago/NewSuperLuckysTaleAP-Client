using System;
using System.Reflection;
using HarmonyLib;
using Playful.SuperLucky.Gameplay.GameProgress;
using Playful.SuperLucky.UI;
using Playful.SuperLucky.WorldMap;
using Playful.Unity.Config;
using Playful.Unity.Debug;

namespace NewSuperLuckysTale_APClient.patches;

[HarmonyPatch(typeof(UIChapterSelectButton))]
public class UIChapterSelectButton_Patches
{
    static readonly MethodInfo BaseStart = AccessTools.Method(typeof(UIButton), "Start");
    
    [HarmonyPatch(nameof(UIChapterSelectButton.Start))]
    [HarmonyPrefix]
    public static bool Start(UIChapterSelectButton __instance)
    {
        var baseStart = AccessTools.MethodDelegate<Action>(BaseStart, __instance, virtualCall: false);
        baseStart();
        __instance.Events.RegisterEventHandler<UISelectAttemptEvent>(__instance.OnSelectAttemptEvent);
        __instance._unlockRequirement = new GameProgressRequirement();
        __instance._unlockRequirement.RequirementType = GameProgressRequirement.GameProgressRequirementType.UnlockedChapter;
        if (!string.IsNullOrEmpty(__instance._chapterName))
        {
            var hub = Levels.GetHubData(__instance._chapterName)?.Hub;
            if (hub == Hub.Foxington && !(ArchipelagoHandler.Instance.slotData?.IncludeFoxington ?? false))
                __instance.DisableButton(true);
        }
        else
        {
            var worldMapManager = TypeRegistry.Resolve<IWorldMapManager>();
            if (worldMapManager == null)
            {
                DebugPlayful.LogError("ChapterNode.DeriveSceneName: IWorldMapManager is null!");
                UnityEngine.Object.Destroy(__instance.gameObject);
            }
            else
            {
                __instance._unlockRequirement.ChapterName = worldMapManager.GetCurrentRegionId();
                if (__instance._unlockRequirement.IsRequirementComplete())
                    return false;
                UnityEngine.Object.Destroy(__instance.gameObject);
            }
        }
        return false;
    }
}