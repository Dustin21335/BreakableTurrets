using UnityEngine;

namespace BreakableTurrets.Components
{
    public class TurretHealth : MonoBehaviour
    {
        public int CurrentHealth { get; private set; }

        private void Awake()
        {
            CurrentHealth = Plugin.ConfigMaxHealth.Value;
            Plugin.Logger.LogInfo($"Turret initialized with {CurrentHealth} health.");
        }

        public void Damage(int damage)
        {
            CurrentHealth = Mathf.Max(0, CurrentHealth - damage);
            if (CurrentHealth > 0) return;
            GetComponent<Turret>().ToggleTurretEnabled(false);
        }
    }
}