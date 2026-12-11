using Playful.SuperLucky.Records;

namespace NewSuperLuckysTale_APClient;

public class BlackboardHelper
{
    private static readonly string[] defaultTrueKeys =
    [
        "SpookyHub_IntroPlayed",
        "SpookyTrain_NPC_Reveal_PlayedOnce",
        "Haunt_Greg_TerrorTrain_Enabled",
        "SpookyTrainGate_Opened",
        "BurrowRun_03_NPC_Reveal_PlayedOnce",
        "LoopyLanterns_NPC_Reveal_PlayedOnce",
        "CH2_HUB_INTRO",
        "HC_Hub_Intro_Finished",
        "GI_Intro_Sequence_Complete",
        "FTON_WatchedHubIntro",
    ];
    
    public static void SetDefaults()
    {
        if (SuperLuckyRecordManager.Instance?.GlobalBlackboard == null) 
            return;
        foreach (var key in defaultTrueKeys)
            SuperLuckyRecordManager.Instance.GlobalBlackboard.SetBool(key, true, "AP_DEFAULT");
    }
}