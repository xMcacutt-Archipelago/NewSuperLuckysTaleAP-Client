using HarmonyLib;
using Playful.SuperLucky.Records;
using Playful.SuperLucky.WorldMap;
using Playful.Unity.Config;

namespace NewSuperLuckysTale_APClient.patches;

[HarmonyPatch(typeof(SuperLuckyLevelStats))]
public class SuperLuckyLevelStats_Patches
{
    [HarmonyPatch(nameof(SuperLuckyLevelStats.CollectItem))]
    [HarmonyPrefix]
    public static void CollectItem_Prefix(SuperLuckyLevelStats __instance, string id)
    {
        if (id != "shamrock1")
            return;
        var worldMapManager = TypeRegistry.Resolve<IWorldMapManager>();
        if (worldMapManager == null)
            return;
        var levelId = worldMapManager.GetCurrentLevelId();

        var data = Levels.GetData(levelId);
        if (data == null)
        {
            PluginMain.logger.LogWarning($"Level data could not be found for {levelId}");
            return;
        }

        var location = data switch
        {
            LevelData level => 0x100 + (int)level.Hub * 0x20 + level.LevelLocationIndex * 0x4,
            PuzzleData puzzle => 0x1A0 + (int)puzzle.Hub * 0x10 + puzzle.LevelLocationIndex,
            _ => -1
        };
        
        if (location != -1) 
            ArchipelagoHandler.Instance.CheckLocation(location);
    }
}