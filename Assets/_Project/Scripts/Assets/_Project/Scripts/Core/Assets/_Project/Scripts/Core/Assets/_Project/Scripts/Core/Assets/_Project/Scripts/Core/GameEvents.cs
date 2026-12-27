
using System;
using UnityEngine;

namespace DemonSlayer.Core
{
    public static class GameEvents
    {
        public static event Action<CombatState> OnCombatStateChanged;
        public static event Action<float> OnBreathingCooldownUpdated;
        public static event Action<int> OnHealthChanged;
        public static event Action<int> OnStaminaChanged;
        public static event Action<BreathingFormSlot> OnBreathingFormSelected;

        public static void RaiseCombatStateChanged(CombatState state)
        {
            OnCombatStateChanged?.Invoke(state);
        }

        public static void RaiseBreathingCooldownUpdated(float normalizedValue)
        {
            OnBreathingCooldownUpdated?.Invoke(
                Mathf.Clamp01(normalizedValue)
            );
        }

        public static void RaiseHealthChanged(int health)
        {
            OnHealthChanged?.Invoke(Mathf.Max(0, health));
        }

        public static void RaiseStaminaChanged(int stamina)
        {
            OnStaminaChanged?.Invoke(Mathf.Max(0, stamina));
        }

        public static void RaiseBreathingFormSelected(BreathingFormSlot slot)
        {
            OnBreathingFormSelected?.Invoke(slot);
        }

        [RuntimeInitializeOnLoadMethod(
            RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetAll()
        {
            OnCombatStateChanged = null;
            OnBreathingCooldownUpdated = null;
            OnHealthChanged = null;
            OnStaminaChanged = null;
            OnBreathingFormSelected = null;
        }
    }
}
