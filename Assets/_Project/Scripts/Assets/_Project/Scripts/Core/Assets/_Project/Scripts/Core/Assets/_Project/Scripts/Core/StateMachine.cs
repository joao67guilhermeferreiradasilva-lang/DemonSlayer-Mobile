
using System;
using UnityEngine;

namespace DemonSlayer.Core
{
    public class StateMachine
    {
        public event Action<CombatState, CombatState> OnStateChanged;

        public CombatState CurrentState { get; private set; } = CombatState.Idle;

        private bool isTransitioning;

        public bool TryChangeState(CombatState newState)
        {
            if (isTransitioning || CurrentState == newState)
                return false;

            if (!IsValidTransition(newState))
                return false;

            isTransitioning = true;

            CombatState previousState = CurrentState;
            CurrentState = newState;

            try
            {
                OnStateChanged?.Invoke(previousState, newState);
            }
            finally
            {
                isTransitioning = false;
            }

            return true;
        }

        public void Reset()
        {
            if (isTransitioning)
                return;

            CombatState previousState = CurrentState;
            CurrentState = CombatState.Idle;

            if (previousState != CombatState.Idle)
                OnStateChanged?.Invoke(previousState, CombatState.Idle);
        }

        private bool IsValidTransition(CombatState newState)
        {
            if (CurrentState == CombatState.Dead)
                return false;

            if (newState == CombatState.Dead)
                return true;

            if (CurrentState == CombatState.KnockedDown)
                return newState == CombatState.Idle;

            return true;
        }
    }
}
