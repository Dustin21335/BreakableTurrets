using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using System.Reflection;

namespace BreakableTurrets
{
    [BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
    public class Plugin : BaseUnityPlugin
    {
        internal new static ManualLogSource Logger { get; private set; }

        internal static ConfigEntry<bool> ConfigEnabled { get; private set; }
        internal static ConfigEntry<int> ConfigMaxHealth { get; private set; }
        internal static ConfigEntry<bool> ConfigHitmarkerCompatibility { get; private set; }


        private void Awake()
        {
            Logger = base.Logger;
            ConfigEnabled = Config.Bind("General", "Enabled", true, "Enable or disable the mod.");
            ConfigMaxHealth = Config.Bind("General", "MaxHealth", 5, "Sets the maximum health of a turret.");
            ConfigHitmarkerCompatibility = Config.Bind("Compatibility", "Hitmarker", true, "Enable Hitmarker compatibility.");
            Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly(), MyPluginInfo.PLUGIN_GUID);
            Logger.LogInfo($"{MyPluginInfo.PLUGIN_NAME} is loaded!");
        }
    }
}
