using BreakableTurrets.Components;
using HarmonyLib;

namespace BreakableTurrets.Patches
{
    [HarmonyPatch(typeof(Turret), "Start")]
    internal static class TurretStartPatch
    {
        [HarmonyPostfix]
        private static void Postfix(Turret __instance)
        {
            if (!__instance.IsServer) return;
            if (__instance.GetComponent<TurretHealth>() == null) __instance.gameObject.AddComponent<TurretHealth>();
        }
    }
}
