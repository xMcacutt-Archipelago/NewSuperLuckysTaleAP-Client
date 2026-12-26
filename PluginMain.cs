using System.IO;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using TemplatePlugin;
using HarmonyLib;
using NewSuperLuckysTale_APClient.ui;
using UnityEngine;

namespace NewSuperLuckysTale_APClient
{
    [BepInPlugin(TemplatePluginInfo.PLUGIN_GUID, TemplatePluginInfo.PLUGIN_NAME, Version)]
    public class PluginMain : BaseUnityPlugin
    {
        public const string GameName = TemplatePluginInfo.GAME_NAME;
        public const string WorldVersion = "1.2.0";
        public const string Version = "1.2.2";
        public static string ModPath = null!;
        public static ConfigEntry<string> Server = null!;
        public static ConfigEntry<string> Slot = null!;
        public static ConfigEntry<string> Password = null!;
        public static ConfigEntry<bool> EnableDebugLogging = null!;
        public static ConfigEntry<bool> FilterLog = null!;
        public static ConfigEntry<float> MessageInTime = null!;
        public static ConfigEntry<float> MessageHoldTime = null!;
        public static ConfigEntry<float> MessageOutTime = null!;
        public static ConfigEntry<bool> EnableRunInBackground = null!;

        private readonly Harmony _harmony = new(TemplatePluginInfo.PLUGIN_GUID);
        public static ManualLogSource logger = null!;

        private static ConfigFile _config = null!;
        public static ItemHandler ItemHandler = null!;
        public static LevelOverlay LevelOverlay = null!;

        void Awake()
        {
            ModPath = Path.GetDirectoryName(Info.Location)!;
            NewSuperLuckysTale_APClient.Logger.Init();
            Application.runInBackground = true;
            logger = Logger;
            _harmony.PatchAll();
            var ap = new GameObject("APClient");
            ap.transform.SetParent(transform);
            DontDestroyOnLoad(ap);
            LevelOverlay = ap.AddComponent<LevelOverlay>();
            ap.AddComponent<ArchipelagoHandler>();
            ItemHandler = ap.AddComponent<ItemHandler>();
            DontDestroyOnLoad(gameObject);
            _config = Config;
            BindConfig();
        }

        void BindConfig()
        {
            Server = _config.Bind(
                "Connection",
                "Server",
                "archipelago.gg:38281",
                "The server to connect to."
            );
            
            Slot = _config.Bind(
                "Connection",
                "Slot",
                "",
                "The slot to connect with."
            );
            
            Password = _config.Bind(
                "Connection",
                "Password",
                "",
                "The password to connect with."
            );
            
            EnableDebugLogging = _config.Bind(
                "Logging",
                "EnableDebugLogging",
                false,
                "Enables or disables debug logging in the Archipelago Console."
            );
            
            FilterLog = _config.Bind(
                "Logging",
                "FilterLog",
                false,
                "Filter the archipelago log to only show messages relevant to you."
            );
            
            MessageInTime = _config.Bind(
                "Logging",
                "MessageInTime",
                0.25f,
                "How long messages take to animate in."
            );
            
            MessageHoldTime = _config.Bind(
                "Logging",
                "MessageHoldTime",
                3f,
                "How long messages stay in the log before animating out."
            );
            
            MessageOutTime = _config.Bind(
                "Logging",
                "MessageOutTime",
                0.5f,
                "How long messages stay in the log before animating out."
            );
            
            EnableRunInBackground = _config.Bind(
                "Gameplay",
                "RunInBackground",
                true,
                "Whether the game should continue running when tabbed out."
            );
        }

        public static void ReloadConfig() => _config.Reload();
    }
}