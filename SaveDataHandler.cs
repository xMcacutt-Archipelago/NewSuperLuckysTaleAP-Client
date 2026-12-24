using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;

namespace NewSuperLuckysTale_APClient;

public class CustomSaveData
{
    public int ItemIndex;
    public List<LevelUnlockItem> LevelUnlocks = [];
    public int Clovers;
    public int Medals;
    public List<Hub> FoxHoleUnlocks = [];
    public List<NSLTItem> FoxingtonUnlocks = [];
    public List<Hub> BossesBeaten = [];
    public bool CanDive = false;
    public bool CanBurrow = false;
    public bool CanDoubleJump = false;
    public bool CanSpin = false;
}

public class SaveDataHandler
{			
    public static CustomSaveData Data = new();
    
    private static string SavePath
    {
        get
        {
            var text = Path.Combine(Application.dataPath, "SavesDir");
            return Path.Combine(
                text,
                $"Archipelago/{ArchipelagoHandler.Instance.Seed}_{ArchipelagoHandler.Instance.Slot}.json"
            );
        }
    }

    public static void Load()
    {
        if (!ArchipelagoHandler.Instance.IsConnected)
            return;
        if (!File.Exists(SavePath))
            Save();
        var json = File.ReadAllText(SavePath);
        var tempData = JsonConvert.DeserializeObject<CustomSaveData>(json);
        if (tempData == null)
            return;
        Data.ItemIndex = tempData.ItemIndex;
        Data.LevelUnlocks = tempData.LevelUnlocks;
        Data.Clovers = tempData.Clovers;
        Data.FoxingtonUnlocks = tempData.FoxingtonUnlocks;
        Data.FoxHoleUnlocks = tempData.FoxHoleUnlocks;
        Data.Medals = tempData.Medals;
        Data.BossesBeaten = tempData.BossesBeaten;
        Data.CanBurrow = tempData.CanBurrow;
        Data.CanDive = tempData.CanDive;
        Data.CanDoubleJump = tempData.CanDoubleJump;
        Data.CanSpin = tempData.CanSpin;
    }
    
    public static void Save()
    {
        if (!ArchipelagoHandler.Instance.IsConnected)
            return;
        Directory.CreateDirectory(Path.GetDirectoryName(SavePath)!);
        var text = JsonConvert.SerializeObject(Data);
        File.WriteAllText(SavePath, text);
    }
}