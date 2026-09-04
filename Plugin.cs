using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;

namespace FairEnemyAI;

[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class Plugin : BaseUnityPlugin
{
    public const string PluginGuid = "modcraft.silksong.fair-enemy-ai";
    public const string PluginName = "Fair Enemy AI";
    public const string PluginVersion = "1.1.1";

    internal static ConfigEntry<bool> AttackGuardEnabled { get; private set; } = null!;

    internal static ConfigEntry<float> ViewportInset { get; private set; } = null!;

    internal static ConfigEntry<bool> LogBlockedAttacks { get; private set; } = null!;

    internal static ConfigEntry<bool> RetreatDelayEnabled { get; private set; } = null!;

    internal static ConfigEntry<float> RetreatActivationDelay { get; private set; } = null!;

    internal static ConfigEntry<float> RetreatResetHysteresis { get; private set; } = null!;

    internal static ManualLogSource Log { get; private set; } = null!;

    private Harmony? harmony;

    private void Awake()
    {
        Log = Logger;
        AttackGuardEnabled = Config.Bind(
            "OffscreenAttackGuard",
            "Enabled",
            true,
            "Block an enemy attack commit unless the enemy's complete body is inside the gameplay camera.");
        ViewportInset = Config.Bind(
            "OffscreenAttackGuard",
            "ViewportInset",
            0.01f,
            new ConfigDescription(
                "Normalized inward screen margin required around the complete enemy body. 0.01 means one percent on every edge.",
                new AcceptableValueRange<float>(0f, 0.1f)));
        LogBlockedAttacks = Config.Bind(
            "Diagnostics",
            "LogBlockedAttacks",
            false,
            "Write one debug entry for each rejected attack commit.");
        RetreatDelayEnabled = Config.Bind(
            "DistanceControl",
            "RetreatDelayEnabled",
            true,
            "Delay the close-range repulsion used by DistanceFly enemies without delaying their normal pursuit.");
        RetreatActivationDelay = Config.Bind(
            "DistanceControl",
            "RetreatActivationDelay",
            0.25f,
            new ConfigDescription(
                "Seconds after entering the too-close range before distance-control retreat activates.",
                new AcceptableValueRange<float>(0f, 1f)));
        RetreatResetHysteresis = Config.Bind(
            "DistanceControl",
            "RetreatResetHysteresis",
            1f,
            new ConfigDescription(
                "Extra world-space distance the player must open before another retreat delay is granted.",
                new AcceptableValueRange<float>(0f, 5f)));

        harmony = new Harmony(PluginGuid);
        harmony.PatchAll(Assembly.GetExecutingAssembly());
        Logger.LogInfo(
            $"{PluginName} {PluginVersion} loaded; attack guard={AttackGuardEnabled.Value}, " +
            $"inset={ViewportInset.Value:0.###}, retreat delay={RetreatDelayEnabled.Value} ({RetreatActivationDelay.Value:0.###}s).");
    }

    private void OnDestroy()
    {
        harmony?.UnpatchSelf();
    }
}
