using System;
using System.Collections.Generic;
using TemplatePlugin;

namespace NewSuperLuckysTale_APClient;

public class SlotData
{
    public string ModVersion;
    public bool DeathLink;
    public bool IncludeFoxington;
    public int FoxingtonMedals;
    public int BossClovers;
    public bool RequireBosses;
    public bool MoveRando;
    
    public SlotData(Dictionary<string, object> slotDict)
    {
        //foreach (var x in slotDict) Logger.LogInfo($"{x.Key} {x.Value}");
        ModVersion = (string)slotDict["ModVersion"];
        if (ModVersion != PluginMain.WorldVersion)
            throw new Exception($"Mod version mismatch | apworld-{ModVersion} | mod-{PluginMain.Version} |");
        DeathLink = (long)slotDict["DeathLink"] == 1;
        if (DeathLink)
            ArchipelagoHandler.Instance.UpdateTags(["DeathLink"]);
        IncludeFoxington = (long)slotDict["IncludeFoxington"] == 1;
        RequireBosses = (long)slotDict["RequireBosses"] == 1;
        FoxingtonMedals = (int)(long)slotDict["FoxingtonMedals"];
        BossClovers = (int)(long)slotDict["BossClovers"];
        MoveRando = (long)slotDict["MoveRando"] == 1;
    }
}