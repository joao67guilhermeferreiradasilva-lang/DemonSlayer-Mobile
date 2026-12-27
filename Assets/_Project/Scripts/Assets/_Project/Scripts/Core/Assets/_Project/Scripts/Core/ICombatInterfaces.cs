
using UnityEngine;

namespace DemonSlayer.Core
{
    public interface IDamageable
    {
        void TakeDamage(DamagePayload damage);
    }

    public interface ICombatant
    {
        CombatState CurrentCombatState { get; }
        bool IsAlive { get; }
    }

    public interface IPlayerInputProvider
    {
        Vector2 MoveInput { get; }
        Vector2 LookInput { get; }
        bool AttackPressed { get; }
        bool GuardPressed { get; }
        bool DashPressed { get; }
        BreathingFormSlot SelectedFormSlot { get; }
    }

    public interface ICombatTarget
    {
        Transform TargetTransform { get; }
        bool CanBeTargeted { get; }
    }
}
