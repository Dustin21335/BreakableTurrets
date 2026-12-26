using BreakableTurrets.Compatibility;
using BreakableTurrets.Components;
using HarmonyLib;
using System.Reflection;

namespace BreakableTurrets.Patches
{
    [HarmonyPatch(typeof(Turret))]
    internal static class TurretHitPatch
    {
        [HarmonyTargetMethod]
        private static MethodBase TargetMethod()
        {
            InterfaceMapping interfaceMapping = typeof(Turret).GetInterfaceMap(typeof(IHittable));
            for (int i = 0; i < interfaceMapping.InterfaceMethods.Length; i++)
            {
                if (interfaceMapping.InterfaceMethods[i].Name == nameof(IHittable.Hit)) return interfaceMapping.TargetMethods[i];
            }
            return null;
        }

        [HarmonyPostfix]
        private static void HitPostfix(Turret __instance, int force, bool __result)
        {
            if (!__result) return;
            if (__instance.IsServer)
            {
                TurretHealth turretHealth = __instance.GetComponent<TurretHealth>();
                if (turretHealth == null) turretHealth = __instance.gameObject.AddComponent<TurretHealth>();
                turretHealth.Damage(force);
            }
            HitmarkerCompatibility.Show("Turret", force, false);
        }
    }
}