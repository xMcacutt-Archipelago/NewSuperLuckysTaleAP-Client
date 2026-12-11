using HarmonyLib;
using Playful.SuperLucky.Timeline;
using Playful.SuperLucky.WorldMap;
using Playful.Unity.Config;

namespace NewSuperLuckysTale_APClient.patches;

[HarmonyPatch(typeof(DoorShamrockCountBehaviour))]
public class DoorShamrockCountBehaviour_Patches
{
    [HarmonyPatch(nameof(DoorShamrockCountBehaviour.UpdateText))]
    [HarmonyPrefix]
    public static bool UpdateText_Prefix(DoorShamrockCountBehaviour __instance, float progress)
    {
        if (__instance._progressText == null)
            return false;
        var worldMapManager = TypeRegistry.Resolve<IWorldMapManager>();
        PluginMain.logger.LogWarning("reg id => " + (worldMapManager == null ? "null" : worldMapManager.GetCurrentRegionId()));
        var requiredShamrocks = worldMapManager == null ? 0 : Levels.GetRequiredShamrocks(worldMapManager.GetCurrentRegionId());
        var shamrocksCollected = SaveDataHandler.Data.Clovers;
        var num = requiredShamrocks - shamrocksCollected;
        __instance._progressText.text = ((num <= 0) ? string.Empty : num.ToString());
        return false;
    }
}