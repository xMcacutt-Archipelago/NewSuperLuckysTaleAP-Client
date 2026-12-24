using System;
using System.Collections.Generic;
using System.Linq;
using Playful.SuperLucky.Records;
using Playful.SuperLucky.WorldMap;

namespace NewSuperLuckysTale_APClient;

public enum LevelUnlockItem
{
   HeavyHeads = 0x101,
   Aqueducts = 0x102,
   GoFetch = 0x103,
   DungeonRun = 0x104,
   PiggyPeril = 0x105,
   EggRoll = 0x106,
   RipeRoller = 0x107,
   PungentPaths = 0x108,
   HarvestFestival = 0x109,
   EightFoldPath = 0x10A,
   LadderMatch = 0x10B,
   MelonMadness = 0x10C,
   PeacefulPlace = 0x10D,
   CrawlWalkRun = 0x10E,
   SecuringTheTalent = 0x10F,
   TrappedInParadise = 0x110,
   ThreeCanonSalute = 0x111,
   CarnivalCourt = 0x112,
   TerrorTrain = 0x113,
   GraveAwakening = 0x114,
   DungeonCrawl = 0x115,
   Jump = 0x116,
   Pressure = 0x117,
   TopThat = 0x118,
   Dig = 0x119,
   Nowhere = 0x11A,
   Afraid = 0x11B,
   RollMe = 0x11C,
   Lonely = 0x11D,
   Heels = 0x11E,
   Revenge = 0x11F,
   Rock = 0x120,
   RollWithIt = 0x121,
   Fluffle = 0x122,
   Time = 0x123,
   Wrigglemania = 0x124,
}

public enum FoxHoleUnlockItem
{
   SkyCastle = 0x151,
   VeggieVillage = 0x152,
   WrestfulRetreat = 0x153,
   GillyIsland = 0x154,
   Hauntingham = 0x155,
}

public enum Hub
{
   SkyCastle = 0x0,
   VeggieVillage = 0x1,
   WrestfulRetreat = 0x2,
   GillyIsland = 0x3,
   Hauntingham = 0x4,
   Foxington = 0x5,
}

public class LevelDataBase(string levelId, Hub hub, int levelLocationIndex = -1)
{
   public string LevelId = levelId;
   public Hub Hub = hub;
   public int LevelLocationIndex = levelLocationIndex;
}

public class LevelData(
   string levelId, 
   Hub hub, 
   int levelLocationIndex,
   string levelName, 
   LevelUnlockItem levelUnlockItem) 
   : LevelDataBase(levelId, hub, levelLocationIndex)
{
   public string LevelName = levelName;
   public LevelUnlockItem LevelUnlockItem = levelUnlockItem;
}

public class HubData(
   string levelId, 
   Hub hub,
   string regionString)   
   : LevelDataBase(levelId, hub)
{
   public string RegionString = regionString;
}

public class PuzzleData(string levelId, Hub hub, int levelLocationIndex) 
   : LevelDataBase(levelId, hub, levelLocationIndex);

public class FoxingtonLevelData(string levelId, Hub hub, int levelLocationIndex, int hotDogIndex, FoxingtonLevelType levelType, string levelCompleteKey, string levelName)
   : LevelDataBase(levelId, hub, levelLocationIndex)
{
   public int HotDogIndex = hotDogIndex;
   public FoxingtonLevelType LevelType = levelType;
   public string LevelCompleteKey = levelCompleteKey;
   public string LevelName = levelName;
}

public enum FoxingtonLevelType
{
   CH1P,
   Lyd,
   Warrior
}

public class BossData(string levelId, Hub hub) 
   : LevelDataBase(levelId, hub);

public class Levels
{
   public static Dictionary<Hub, SuperLuckyRecordManager.Region> hubToRegion = new()
   {
      { Hub.SkyCastle, SuperLuckyRecordManager.Region.Skyworld },
      { Hub.VeggieVillage, SuperLuckyRecordManager.Region.VeggieVillage },
      { Hub.WrestfulRetreat, SuperLuckyRecordManager.Region.HolidayCanyon },
      { Hub.GillyIsland, SuperLuckyRecordManager.Region.GillyIsland },
      { Hub.Hauntingham, SuperLuckyRecordManager.Region.MostlyGhostly },
      { Hub.Foxington, SuperLuckyRecordManager.Region.Foxington },
   };
   
   public static Dictionary<SuperLuckyRecordManager.Region, Hub> regionToHub = new()
   {
      { SuperLuckyRecordManager.Region.Skyworld, Hub.SkyCastle },
      { SuperLuckyRecordManager.Region.VeggieVillage, Hub.VeggieVillage },
      { SuperLuckyRecordManager.Region.HolidayCanyon, Hub.WrestfulRetreat },
      { SuperLuckyRecordManager.Region.GillyIsland, Hub.GillyIsland },
      { SuperLuckyRecordManager.Region.MostlyGhostly, Hub.Hauntingham },
      { SuperLuckyRecordManager.Region.Foxington, Hub.Foxington },
   };
   
   private static readonly List<HubData> _hubs =
   [
      new("Chapter01_Hub_Skyworld", Hub.SkyCastle, "chapter_a"),
      new("Chapter02_Hub_VeggieVillage", Hub.VeggieVillage, "chapter_b"),
      new("Chapter03_Hub_HolidayCanyon", Hub.WrestfulRetreat, "chapter_c"),
      new("Chapter05_Hub_GillyIsland", Hub.GillyIsland, "chapter_d"),
      new("Chapter04_Hub_MostlyGhostly", Hub.Hauntingham, "chapter_e"),
      new("Chapter06_Hub_Foxington", Hub.Foxington, "chapter_f"),
   ];

   private static readonly List<BossData> _bosses =
   [
      new("SC_Arena_02", Hub.SkyCastle),
      new("VV_Boss_01", Hub.VeggieVillage),
      new("HC_Boss_01", Hub.WrestfulRetreat),
      new("GI_Boss_01", Hub.GillyIsland),
      new("SP_Boss_01", Hub.Hauntingham),
   ];

   private static readonly List<PuzzleData> _puzzles =
   [
      new("MG_SlidingBlock_A", Hub.SkyCastle, 0),
      new("MG_SlidingBlock_B", Hub.SkyCastle, 1),
      new("MG_SlidingBlock_C", Hub.SkyCastle, 2),
      new("MG_SlidingBlock_D", Hub.SkyCastle, 3),
      new("MG_SlidingBlock_E", Hub.SkyCastle, 4),
      new("MG_SlidingBlock_F", Hub.SkyCastle, 5),

      new("MG_Marble_A_Intro", Hub.VeggieVillage, 0),
      new("MG_Marble_B_Intro", Hub.VeggieVillage, 1),

      new("MG_SlidingBlock_G", Hub.WrestfulRetreat, 0),
      new("MG_SlidingBlock_H", Hub.WrestfulRetreat, 1),
      new("MG_SlidingBlock_I", Hub.WrestfulRetreat, 2),
      new("MG_SlidingBlock_J", Hub.WrestfulRetreat, 3),
      new("MG_SlidingBlock_K", Hub.WrestfulRetreat, 4),
      new("MG_SlidingBlock_L", Hub.WrestfulRetreat, 5),

      new("MG_SlidingBlock_M", Hub.GillyIsland, 0),
      new("MG_SlidingBlock_N", Hub.GillyIsland, 1),
      new("MG_SlidingBlock_O", Hub.GillyIsland, 2),
      new("MG_SlidingBlock_P", Hub.GillyIsland, 3),
      new("MG_SlidingBlock_Q", Hub.GillyIsland, 4),
      new("MG_SlidingBlock_R", Hub.GillyIsland, 5),

      new("MG_Marble_C_Intro", Hub.Hauntingham, 0),
      new("MG_Marble_D_Intro", Hub.Hauntingham, 1),
   ];

   private static readonly List<LevelData> _levels = [
      new("SC_GatheringGolems_01", Hub.SkyCastle, 0, "Heavy Heads", LevelUnlockItem.HeavyHeads),
      new("2D_FallGrind_01", Hub.SkyCastle, 1, "Aqueducts", LevelUnlockItem.Aqueducts),
      new("SC_EmberRun_01", Hub.SkyCastle, 2, "Go Fetch", LevelUnlockItem.GoFetch),
      new("MG_BurrowRun_01", Hub.SkyCastle, 3, "Dungeon Run", LevelUnlockItem.DungeonRun),

      new("2D_FogFactory", Hub.VeggieVillage, 0, "Piggy Peril", LevelUnlockItem.PiggyPeril),
      new("VV_EggRoll_D", Hub.VeggieVillage, 1, "Egg Roll", LevelUnlockItem.EggRoll),
      new("VV_RipeRollers", Hub.VeggieVillage, 2, "Ripe Roller", LevelUnlockItem.RipeRoller),
      new("VV_GarlicKing", Hub.VeggieVillage, 3, "Pungent Paths", LevelUnlockItem.PungentPaths),
      new("VV_FoggyBottomTrio", Hub.VeggieVillage, 4, "Harvest Festival", LevelUnlockItem.HarvestFestival),
      
      new("e12_FoldingFrenzy_01", Hub.WrestfulRetreat, 0, "8 Fold Path", LevelUnlockItem.EightFoldPath),
      new("c14b_LookTileWalker", Hub.WrestfulRetreat, 1, "Ladder Match of the Mind", LevelUnlockItem.LadderMatch),
      new("2D_JuicyTubes_02", Hub.WrestfulRetreat, 2, "Melon Madness", LevelUnlockItem.MelonMadness),
      new("HC_Spelunking", Hub.WrestfulRetreat, 3, "Peaceful Place", LevelUnlockItem.PeacefulPlace),
      new("MG_BurrowRun_02", Hub.WrestfulRetreat, 4, "Crawl, Walk, Run", LevelUnlockItem.CrawlWalkRun),
      
      new("GI_SecureTheTalent_01", Hub.GillyIsland, 0, "Securing the Talent", LevelUnlockItem.SecuringTheTalent),
      new("GI_SunburnMaze_01", Hub.GillyIsland, 1, "Trapped in Paradise", LevelUnlockItem.TrappedInParadise),
      new("GI_PiratesAbound_01", Hub.GillyIsland, 2, "Three Canon Salute", LevelUnlockItem.ThreeCanonSalute),
      
      new("SP_Carnival_D", Hub.Hauntingham, 0, "Carnival Court", LevelUnlockItem.CarnivalCourt),
      new("MG_SpookyTrain", Hub.Hauntingham, 1, "Terror Train", LevelUnlockItem.TerrorTrain),
      new("MG_LoopyLanterns_03", Hub.Hauntingham, 2, "Grave Awakening", LevelUnlockItem.GraveAwakening),
      new("MG_BurrowRun_03", Hub.Hauntingham, 3, "Dungeon Crawl", LevelUnlockItem.DungeonCrawl),
   ];

   private static readonly List<FoxingtonLevelData> _foxingtonLevels =
   [
      new("LadderChallenge", Hub.Foxington, 0, 6, FoxingtonLevelType.CH1P, "FTON_Played_Ladder_LevelComplete", "Step By Step"),
      new("GhostRunnerChallenge_A", Hub.Foxington, 1, 7, FoxingtonLevelType.CH1P, "FTON_Played_GhostRunner_LevelComplete", "I Ain't Afraid"),
      new("ConveyorBeltChallenge_A", Hub.Foxington, 2, 2, FoxingtonLevelType.CH1P, "FTON_Played_Conveyor_LevelComplete", "A Road to Nowhere"),
      new("burrowChallenge", Hub.Foxington, 3, 1, FoxingtonLevelType.CH1P, "FTON_Played_BurrowChallenge_LevelComplete", "Under Pressure"),
      new("MushroomChallenge_A", Hub.Foxington, 4, 3, FoxingtonLevelType.CH1P, "FTON_Played_Mushroom_LevelComplete", "Might as Well Jump"),
      new("SinkingChallenge_A", Hub.Foxington, 5, 4, FoxingtonLevelType.CH1P, "FTON_Played_Sinking_LevelComplete", "Top That"),
      new("MG_BurrowRun_04", Hub.Foxington, 6, 5, FoxingtonLevelType.CH1P, "FTON_Played_BurrowRun_LevelComplete", "Can You Dig It?"),
      new("MG_Marble_E", Hub.Foxington, 7, 11, FoxingtonLevelType.Lyd, "FTON_Puzzle_Marble_E_Complete", "You Roll Me Right Round"),
      new("MG_Marble_F", Hub.Foxington, 8, 12, FoxingtonLevelType.Lyd, "FTON_Puzzle_Marble_F_Complete", "I Love Fox and roll"),
      new("MG_Marble_G", Hub.Foxington, 9, 13, FoxingtonLevelType.Lyd, "FTON_Puzzle_Marble_G_Complete", "Head Over Heels"),
      new("MG_Marble_H", Hub.Foxington, 10, 14, FoxingtonLevelType.Lyd, "FTON_Puzzle_Marble_H_Complete", "Roll With It"),
      new("MG_Marble_I", Hub.Foxington, 11, 15, FoxingtonLevelType.Lyd, "FTON_Puzzle_Marble_I_Complete", "Roller of a Lonely Heart"),
      new("MG_Marble_J", Hub.Foxington, 12, 16, FoxingtonLevelType.Lyd, "FTON_Puzzle_Marble_J_Complete", "Revenge of the Nerd"),
      new("FTON_Combat_Remix_Tess", Hub.Foxington, 13, 8, FoxingtonLevelType.Warrior, "FTON_Played_Tess_LevelComplete", "Gotta Get Back In Time"),
      new("FTON_Combat_Remix_Butons", Hub.Foxington, 14, 9, FoxingtonLevelType.Warrior, "FTON_Played_Butons_LevelComplete", "The Fluffle Shuffle"),
      new("FTON_Arena", Hub.Foxington, 15, 10, FoxingtonLevelType.Warrior, "FTON_Played_Arena_LevelComplete", "Wrigglemania"),
   ];
   
   public static int GetRequiredShamrocks(string region) 
      => (int)(GetHubData(region)?.Hub + 1 ?? 0) * (ArchipelagoHandler.Instance.slotData?.BossClovers ?? 1000);

   public static HubData? GetHubData(Hub hub) 
      => _hubs.FirstOrDefault(h => h.Hub == hub);
   
   public static HubData? GetHubData(string id) 
      => _hubs.FirstOrDefault(h => h.RegionString == id || h.LevelId == id);

   public static LevelData? GetLevelData(LevelInfo info) 
      => _levels.FirstOrDefault(l => l.LevelId == info.Scene);
   
   public static LevelData? GetLevelData(LevelMeta meta) 
      => GetLevelData(meta.LevelInfo);
   
   public static LevelData? GetLevelData(string levelId) 
      => _levels.FirstOrDefault(l => l.LevelId == levelId || l.LevelName == levelId);
   
   public static LevelData? GetLevelData(Hub hub, int levelIndex) 
      => _levels.FirstOrDefault(l => l.Hub == hub && l.LevelLocationIndex == levelIndex);
   
   public static LevelData? GetLevelData(LevelUnlockItem level) 
      => _levels.FirstOrDefault(l => l.LevelUnlockItem == level);
   
   public static PuzzleData? GetPuzzleData(string levelId) 
      => _puzzles.FirstOrDefault(p => p.LevelId == levelId);
   
   public static PuzzleData? GetPuzzleData(Hub hub, int levelIndex) 
      => _puzzles.FirstOrDefault(p => p.Hub == hub && p.LevelLocationIndex == levelIndex);
   
   public static BossData? GetBossData(string levelId)
      => _bosses.FirstOrDefault(b => b.LevelId == levelId);
   
   public static BossData? GetBossData(Hub hub)
      => _bosses.FirstOrDefault(b => b.Hub == hub);

   public static FoxingtonLevelData? GetFoxingtonData(string id)
   {
      var isHotDog = id.StartsWith("HotDog_");
      var isLevelComplete = id.StartsWith("FTON") && id.EndsWith("Complete");
      if (!isHotDog && !isLevelComplete)
         return _foxingtonLevels.FirstOrDefault(f => f.LevelId == id || f.LevelName == id);
      if (isHotDog && int.TryParse(id.Substring(7), out var hotDogId))
         return _foxingtonLevels.FirstOrDefault(f => f.HotDogIndex == hotDogId);
      if (isLevelComplete)
         return _foxingtonLevels.FirstOrDefault(f => f.LevelCompleteKey == id);
      return null;
   }

   public static LevelDataBase? GetData(string levelId)
   {
      var levelData = GetLevelData(levelId);
      if (levelData != null)
         return levelData;
      var puzzleData = GetPuzzleData(levelId);
      if (puzzleData != null)
         return puzzleData;
      var bossData = GetBossData(levelId);
      if (bossData != null)
         return bossData;
      var foxingtonData = GetFoxingtonData(levelId);
      if (foxingtonData != null)
         return foxingtonData;
      return null;
   }
}