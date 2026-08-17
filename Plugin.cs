using BepInEx;

namespace REPOChaosHost;

[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class Plugin : BaseUnityPlugin
{
    public const string PluginGuid = "whitejuice.repo.chaoshost";
    public const string PluginName = "R.E.P.O. Chaos Host";
    public const string PluginVersion = "0.1.0";

    private void Awake()
    {
        Logger.LogInfo($"{PluginName} {PluginVersion} loaded.");
    }
}
