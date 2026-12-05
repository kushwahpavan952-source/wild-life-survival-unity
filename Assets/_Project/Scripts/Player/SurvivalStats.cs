using UnityEngine;

namespace WildLife.Player
{
    /// <summary>
    /// Phase 1 core survival vitals: Health, Hunger, Thirst, and Stamina with starvation/dehydration consequences.
    /// </summary>
    public class SurvivalStats : MonoBehaviour
    {
        public float Health { get; private set; } = 100f;
        public float Hunger { get; private set; } = 100f;
        public float Thirst { get; private set; } = 100f;
        public float Stamina { get; private set; } = 100f;

        public bool IsDead => Health <= 0f;

        public void SetStats(float health, float hunger, float thirst, float stamina)
        {
            Health = Mathf.Clamp(health, 0f, 100f);
            Hunger = Mathf.Clamp(hunger, 0f, 100f);
            Thirst = Mathf.Clamp(thirst, 0f, 100f);
            Stamina = Mathf.Clamp(stamina, 0f, 100f);
        }

        public void TickStats(float dt, bool isSprinting)
        {
            if (IsDead) return;

            Hunger = Mathf.Max(0f, Hunger - (isSprinting ? 0.42f : 0.22f) * dt);
            Thirst = Mathf.Max(0f, Thirst - (isSprinting ? 0.52f : 0.30f) * dt);

            if (isSprinting)
            {
                Stamina = Mathf.Max(0f, Stamina - 18f * dt);
            }
            else
            {
                float regen = (Hunger > 20f && Thirst > 20f) ? 16f : 7f;
                Stamina = Mathf.Min(100f, Stamina + regen * dt);
            }

            float hpDrain = 0f;
            if (Hunger <= 0f) hpDrain += 1.5f;
            if (Thirst <= 0f) hpDrain += 2.0f;

            if (hpDrain > 0f) Health = Mathf.Max(0f, Health - hpDrain * dt);
            else if (Hunger > 65f && Thirst > 65f) Health = Mathf.Min(100f, Health + 0.5f * dt);
        }

        public bool TryConsumeJumpStamina(float cost = 10f)
        {
            if (Stamina < cost) return false;
            Stamina -= cost;
            return true;
        }
    }
}
