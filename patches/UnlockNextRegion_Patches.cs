using HarmonyLib;
using Playful.SuperLucky.Records;
using Playful.SuperLucky.Ui;

namespace NewSuperLuckysTale_APClient.patches;

[HarmonyPatch(typeof(UnlockNextRegion))]
public class UnlockNextRegion_Patches
{
    [HarmonyPatch(nameof(UnlockNextRegion.UnlockRegion))]
    [HarmonyPrefix]
    private static void UnlockRegion(SuperLuckyRecordManager.Region region)
    {
        var hub = Levels.regionToHub[region];
        if (hub == Hub.SkyCastle)
            return;
        var locId = 0x220 + (int)hub - 1;
        if (locId == 0x224) // Defeat Jinx
        {
            ArchipelagoHandler.Instance.Release();
            return;
        }
        SaveDataHandler.Data.BossesBeaten.Add((Hub)((int)hub - 1));
        SaveDataHandler.Save();
        ArchipelagoHandler.Instance.CheckLocation(locId);
    }
}