using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

namespace VanillaLobby;

[BepInPlugin("com.vanillalobby.plugin", "VanillaLobby", "1.0.0")]
public class VanillaLobbyPlugin : BaseUnityPlugin
{
    internal static ManualLogSource Log = null!;

    private void Awake()
    {
        Log = Logger;
        new Harmony("com.vanillalobby.plugin").PatchAll();
        Log.LogInfo("VanillaLobby v1.0.0 loaded!");
    }
}

[HarmonyPatch(typeof(ModdedCheck), nameof(ModdedCheck.GetModdedState))]
internal static class ModdedCheckPatch
{
    [HarmonyPrefix]
    private static bool Prefix(ref ModdedState __result)
    {
        __result = (ModdedState)1;
        VanillaLobbyPlugin.Log.LogDebug("ModdedCheck.GetModdedState() -> Vanilla (patched)");
        return false;
    }
}
