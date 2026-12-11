using System;
using HarmonyLib;
using Playful.SuperLucky.Global;
using Playful.SuperLucky.Records;
using Playful.SuperLucky.Ui;
using Playful.SuperLucky.WorldMap;
using Playful.Unity.Config;
using Playful.Unity.Debug;

namespace NewSuperLuckysTale_APClient.patches;

[HarmonyPatch(typeof(DoorInfo))]
public class DoorInfo_Patches
{
    [HarmonyPatch(nameof(DoorInfo.UpdateUnlockState))]
    [HarmonyPrefix]
    public static bool UpdateUnlockState(DoorInfo __instance, RegionInfo regionInfo, LevelInfo levelInfo, bool forceUnlock = false)
    {
	    if (__instance.gameObject.GetComponent<FoxHole>() != null)
	    {
		    var worldMapManager = TypeRegistry.Resolve<IWorldMapManager>();
		    if (worldMapManager == null)
			    return true;
		    var hub = Levels.GetHubData(worldMapManager.GetCurrentLevelId())?.Hub ?? (Hub)(-1);
		    // PluginMain.logger.LogWarning("LevelId: " + worldMapManager.GetCurrentLevelId());
		    if (hub == Hub.Foxington)
		    {
			    __instance.gameObject.SetActive(CanGoFoxingtonHole(levelInfo)); 
			    return true;
		    }
		    if ((int)hub == -1)
			    return true;
		    var hasFoxHoles = SaveDataHandler.Data.FoxHoleUnlocks.Contains(hub);
		    __instance.gameObject.SetActive(hasFoxHoles);
		    return true;
	    }
	    
	    __instance._regionInfo = regionInfo;
	    __instance._levelInfo = levelInfo;
	    
		if (__instance._autoSignSender != null && __instance._levelInfo != null && !__instance._levelInfo.IsBoss)
			__instance._autoSignSender.TrySendAutoText(__instance._levelInfo.LocalizationKey);
		
		__instance.UpdateInfo(levelInfo);
		
		if (!__instance._isUnlocked)
		{
			var worldMapManager = TypeRegistry.Resolve<IWorldMapManager>();
			if (worldMapManager == null)
			{
				DebugPlayful.LogError("DoorInfo:UpdateUnlockState - TypeRegistry couldn't Resolve IWorldMapManager");
				return false;
			}
			__instance._collectedRegionShamrocks = worldMapManager.GetRegionCollectedShamrockCount(regionInfo.Region);
		}

		if (__instance._levelInfo == null || !__instance._levelInfo.IsBoss)
		{
			__instance._isUnlocked 
				= __instance._levelInfo != null && SaveDataHandler.Data.LevelUnlocks
					  .Contains(Levels.GetLevelData(__instance._levelInfo)?.LevelUnlockItem ?? (LevelUnlockItem)(-1));
		}
		else if (__instance._unlockByShamrockCount)
		{
			var flag = __instance.GetComponent<FoxHole>() != null;
			var requiredShamrocks = Levels.GetRequiredShamrocks(__instance._regionInfo._region);
			var shamrocksCollected = SaveDataHandler.Data.Clovers;
			if (requiredShamrocks <= shamrocksCollected)
			{
				if (__instance._levelInfo.IsBoss || flag)
				{
					if (__instance._levelInfo.Scene != "SP_Boss_01" || CanGoJinx())
					{
						__instance._canBeUnlocked = true;
						if (__instance._unlockInteractionHappened || flag)
							__instance._levelStats.LevelUnlocked.SetValue(1f);
					}
				}
				else if (__instance.NumShamrocksRequired == 0)
					__instance._levelStats.LevelUnlocked.SetValue(1f);
			}
			
			__instance._isUnlocked = __instance._levelStats.IsLevelUnlocked();
			
			if (__instance._unlockTriggerer != null)
				__instance._unlockTriggerer.SetActive(__instance._canBeUnlocked && !__instance._isUnlocked);
			
			if (__instance._progressText != null)
			{
				var num = requiredShamrocks - shamrocksCollected;
				__instance._progressText.text = ((num <= 0) ? string.Empty : num.ToString());
			}
		}
		else
			__instance._isUnlocked = __instance._levelStats.IsLevelUnlocked();

		if (!__instance._isUnlocked) 
			return false;
		
		if (__instance._glowBeacon != null)
			__instance._glowBeacon.SetActive(!__instance._recordLevelInfo.LevelStats.WasLevelComplete());
		
		if (__instance._animator != null && GameConfiguration.HasJustLoadedScene)
			__instance._animator.SetTrigger("LevelGatewayUnlockInstant");

		if (!__instance._levelInfo!.IsBoss || !GameConfiguration.IsInHub) 
			return false;
		
		SuperLuckyRecordManager.Instance.AddTemporaryActiveContainer(__instance._levelInfo.Scene);
		SuperLuckyRecordManager.Instance.UpgradeToMaximumPermanence();
		return false;
    }

    private static bool CanGoFoxingtonHole(LevelInfo levelInfo)
    {
	    var foxingtonData = Levels.GetFoxingtonData(levelInfo.Scene);
	    if (foxingtonData == null)
		    throw new Exception($"FoxingtonData is null for {levelInfo.Scene}");

	    if (foxingtonData.LevelType == FoxingtonLevelType.CH1P)
		    return SaveDataHandler.Data.FoxingtonUnlocks.Contains(NSLTItem.ChipFoxHoles);
	    if (foxingtonData.LevelType == FoxingtonLevelType.Lyd)
		    return SaveDataHandler.Data.FoxingtonUnlocks.Contains(NSLTItem.LydFoxHoles);

	    if (foxingtonData.LevelType == FoxingtonLevelType.Warrior)
	    {
		    var medals = SaveDataHandler.Data.Medals;
		    var warriorLevelIndex = foxingtonData.LevelLocationIndex - 12;
		    var requiredMedals = (ArchipelagoHandler.Instance.slotData?.FoxingtonMedals ?? 1000) * warriorLevelIndex;
		    return medals >= requiredMedals;
	    }
	    
	    return true;
    }


    
    private static bool CanGoJinx()
    {
	    if (!(ArchipelagoHandler.Instance.slotData?.RequireBosses ?? false))
		    return true;

	    if (!SaveDataHandler.Data.BossesBeaten.Contains(Hub.SkyCastle))
		    return false;
	    if (!SaveDataHandler.Data.BossesBeaten.Contains(Hub.VeggieVillage))
		    return false;
	    if (!SaveDataHandler.Data.BossesBeaten.Contains(Hub.WrestfulRetreat))
		    return false;
	    if (!SaveDataHandler.Data.BossesBeaten.Contains(Hub.GillyIsland))
		    return false;

	    if (!(ArchipelagoHandler.Instance.slotData?.IncludeFoxington ?? false)) 
		    return true;

	    if (!SaveDataHandler.Data.BossesBeaten.Contains(Hub.Foxington))
		    return false;

	    return true;
    }
}