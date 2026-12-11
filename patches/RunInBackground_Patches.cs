using HarmonyLib;
using InControl;
using Playful.PlatformLifecycle;

namespace NewSuperLuckysTale_APClient.patches;

[HarmonyPatch(typeof(InControlManager))]
public class InControlManager_Patches
{
    [HarmonyPatch(nameof(InControlManager.OnApplicationFocus))]
    [HarmonyPrefix]
    public static bool OnApplicationFocus_Prefix(InControlManager __instance)
    {
        return !PluginMain.EnableRunInBackground.Value;
    }
    
    [HarmonyPatch(nameof(InControlManager.OnApplicationPause))]
    [HarmonyPrefix]
    public static bool OnApplicationPause_Prefix(InControlManager __instance)
    {
        return !PluginMain.EnableRunInBackground.Value;
    }
}


[HarmonyPatch(typeof(InputManager))]
public class InputManager_Patches
{
    [HarmonyPatch(nameof(InputManager.OnApplicationFocus))]
    [HarmonyPrefix]
    public static bool OnApplicationFocus_Prefix(InputManager __instance)
    {
        return !PluginMain.EnableRunInBackground.Value;
    }
    
    [HarmonyPatch(nameof(InputManager.OnApplicationPause))]
    [HarmonyPrefix]
    public static bool OnApplicationPause_Prefix(InputManager __instance)
    {
        return !PluginMain.EnableRunInBackground.Value;
    }
}


[HarmonyPatch(typeof(AkInitializer))]
public class AkInitializer_Patches
{
    [HarmonyPatch(nameof(AkInitializer.OnApplicationFocus))]
    [HarmonyPrefix]
    public static bool OnApplicationFocus_Prefix(AkInitializer __instance)
    {
        return !PluginMain.EnableRunInBackground.Value;
    }
    
    [HarmonyPatch(nameof(AkInitializer.OnApplicationPause))]
    [HarmonyPrefix]
    public static bool OnApplicationPause_Prefix(AkInitializer __instance)
    {
        return !PluginMain.EnableRunInBackground.Value;
    }
}


[HarmonyPatch(typeof(AkSoundEngineController))]
public class AkSoundEngineController_Patches
{
    [HarmonyPatch(nameof(AkSoundEngineController.OnApplicationFocus))]
    [HarmonyPrefix]
    public static bool OnApplicationFocus_Prefix(AkSoundEngineController __instance)
    {
        return !PluginMain.EnableRunInBackground.Value;
    }
    
    [HarmonyPatch(nameof(AkSoundEngineController.OnApplicationPause))]
    [HarmonyPrefix]
    public static bool OnApplicationPause_Prefix(AkSoundEngineController __instance)
    {
        return !PluginMain.EnableRunInBackground.Value;
    }
}


[HarmonyPatch(typeof(StandaloneLifecycleManager))]
public class StandaloneLifecycleManager_Patches
{
    [HarmonyPatch(nameof(StandaloneLifecycleManager.OnFocusedChanged))]
    [HarmonyPrefix]
    public static bool OnFocusedChanged_Prefix(StandaloneLifecycleManager __instance)
    {
        return !PluginMain.EnableRunInBackground.Value;
    }
}
