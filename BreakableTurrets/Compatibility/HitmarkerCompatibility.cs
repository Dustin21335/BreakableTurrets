using BepInEx.Bootstrap;
using HarmonyLib;
using System;
using System.Reflection;

namespace BreakableTurrets.Compatibility
{
    internal static class HitmarkerCompatibility
    {
        private const string PluginGuid = "com.github.zehsteam.Hitmarker";

        public static void Show(string name, int damage, bool killed)
        {
            if (!Plugin.ConfigHitmarkerCompatibility.Value || !Chainloader.PluginInfos.ContainsKey(PluginGuid)) return;
            try
            {
                Type type = AccessTools.TypeByName($"{PluginGuid}.MonoBehaviours.HitmarkerCanvasBehaviour");
                if (type == null) return;
                FieldInfo instanceField = AccessTools.Field(type, "Instance");
                if (instanceField == null) return;
                object instance = instanceField.GetValue(null);
                if (instance == null) return;
                AccessTools.Method(type, "ShowHitmarker")?.Invoke(instance, [killed]);
                AccessTools.Method(type, "ShowDamageMessage")?.Invoke(instance, [name, damage]);
            }
            catch (Exception exception)
            {
                Plugin.Logger.LogError(exception);
            }
        }
    }
}