using System;
using Unity.Netcode;

namespace DemonSlayer.Core
{
    public enum DamageElement
    {
        None = 0,
        Water = 1,
        Flame = 2,
        Thunder = 3,
        Wind = 4,
        Stone = 5,
        Sun = 6,
        Mist = 7,
        Serpent = 8,
        Sound = 9,
        Love = 10,
        Insect = 11,
        Flower = 12,
        Beast = 13,
        BloodDemonArt = 14
    }

    public enum DamageType
    {
        Slash = 0,
        Pierce = 1,
        Impact = 2,
        Technique = 3,
        Burn = 4,
        Shock = 5,
        TrueDamage = 6
    }

    // Restaurado para Slot0..Slot3 para compatibilidade com IPlayerInputProvider, GameEvents e ICombatInterfaces.
    public enum BreathingFormSlot
    {
        Slot0 = 0,
        Slot1 = 1,
        Slot2 = 2,
        Slot3 = 3
    }

    public enum CombatState
    {
        Idle = 0,
        Moving = 1,
        Attacking = 2,
        Charging = 3,
        Guarding = 4,
        Parrying = 5,
        Staggered = 6,
        Dashing = 7,
        KnockedDown = 8,
        Dead = 9
    }

    [Serializable]
    public struct DamagePayload : INetworkSerializable, IEquatable<DamagePayload>
    {
        public ulong AttackerClientId;
        public ulong TargetNetworkObjectId;
        public float BaseDamage;
        public float PoiseDamage;
        public DamageElement Element;
        public DamageType Type;
        public BreathingFormSlot FormSlot;
        public int ComboStep;
        public bool IsCritical;
        public bool CanBeParried;
        public uint SequenceId;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref AttackerClientId);
            serializer.SerializeValue(ref TargetNetworkObjectId);
            serializer.SerializeValue(ref BaseDamage);
            serializer.SerializeValue(ref PoiseDamage);
            serializer.SerializeValue(ref Element);
            serializer.SerializeValue(ref Type);
            serializer.SerializeValue(ref FormSlot);
            serializer.SerializeValue(ref ComboStep);
            serializer.SerializeValue(ref IsCritical);
            serializer.SerializeValue(ref CanBeParried);
            serializer.SerializeValue(ref SequenceId);
        }

        public bool Equals(DamagePayload other)
        {
            return AttackerClientId == other.AttackerClientId &&
                   TargetNetworkObjectId == other.TargetNetworkObjectId &&
                   BaseDamage.Equals(other.BaseDamage) &&
                   PoiseDamage.Equals(other.PoiseDamage) &&
                   Element == other.Element &&
                   Type == other.Type &&
                   FormSlot == other.FormSlot &&
                   ComboStep == other.ComboStep &&
                   IsCritical == other.IsCritical &&
                   CanBeParried == other.CanBeParried &&
                   SequenceId == other.SequenceId;
        }

        public override bool Equals(object obj)
        {
            return obj is DamagePayload other && Equals(other);
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = AttackerClientId.GetHashCode();
                hash = (hash * 397) ^ TargetNetworkObjectId.GetHashCode();
                hash = (hash * 397) ^ BaseDamage.GetHashCode();
                hash = (hash * 397) ^ PoiseDamage.GetHashCode();
                hash = (hash * 397) ^ (int)Element;
                hash = (hash * 397) ^ (int)Type;
                hash = (hash * 397) ^ (int)FormSlot;
                hash = (hash * 397) ^ ComboStep;
                hash = (hash * 397) ^ IsCritical.GetHashCode();
                hash = (hash * 397) ^ CanBeParried.GetHashCode();
                hash = (hash * 397) ^ (int)SequenceId;
                return hash;
            }
        }

        public static bool operator ==(DamagePayload left, DamagePayload right) => left.Equals(right);
        public static bool operator !=(DamagePayload left, DamagePayload right) => !left.Equals(right);
    }
}
