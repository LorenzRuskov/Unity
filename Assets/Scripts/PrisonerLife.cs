using System;
using System.Collections.Generic;

namespace PrisonMobile
{
    public sealed class Belongings
    {
        private readonly Dictionary<string, int> items = new Dictionary<string, int>(StringComparer.Ordinal);

        public long Cash { get; private set; }

        public int Count(string itemId)
        {
            int count;
            return !string.IsNullOrEmpty(itemId) && items.TryGetValue(itemId, out count) ? count : 0;
        }

        public bool TryAddCash(long amount)
        {
            if (amount <= 0 || Cash > long.MaxValue - amount) return false;
            Cash += amount;
            return true;
        }

        public bool TryAddItem(string itemId, int quantity)
        {
            if (string.IsNullOrWhiteSpace(itemId) || quantity <= 0) return false;

            int current = Count(itemId);
            if (current > int.MaxValue - quantity) return false;
            items[itemId] = current + quantity;
            return true;
        }

        public bool TryMoveCashTo(Belongings destination, long amount)
        {
            if (destination == null || destination == this || amount <= 0 || amount > Cash)
                return false;
            if (!destination.TryAddCash(amount)) return false;

            Cash -= amount;
            return true;
        }

        public bool TryMoveItemTo(Belongings destination, string itemId, int quantity)
        {
            if (destination == null || destination == this || quantity <= 0) return false;

            int available = Count(itemId);
            if (quantity > available || !destination.TryAddItem(itemId, quantity)) return false;

            if (quantity == available) items.Remove(itemId);
            else items[itemId] = available - quantity;
            return true;
        }

        internal void Clear()
        {
            Cash = 0;
            items.Clear();
        }
    }

    // Mutations are performed on the game server after it verifies the action.
    // The scene owns each cache independently of any prisoner's current life.
    public sealed class CellCache
    {
        public CellCache(int cellNumber)
        {
            if (cellNumber < 0) throw new ArgumentOutOfRangeException("cellNumber");
            CellNumber = cellNumber;
            Contents = new Belongings();
        }

        public int CellNumber { get; private set; }
        public Belongings Contents { get; private set; }
    }

    public sealed class PrisonerLife
    {
        public const int MaxHealth = 100;
        public int Health { get; private set; }
        public bool IsAlive { get { return Health > 0; } }
        public Belongings Carried { get; private set; }
        public LifeScore Score { get; private set; }

        public PrisonerLife()
        {
            Health = MaxHealth;
            Carried = new Belongings();
            Score = new LifeScore();
        }

        public int ApplyHit(PrisonerLife attacker, int damage)
        {
            if (!IsAlive || damage <= 0 || (attacker != null && !attacker.IsAlive)) return 0;

            int appliedDamage = Math.Min(Health, damage);
            bool lethal = appliedDamage == Health;
            if (lethal && attacker != null && attacker != this && Carried.Cash > 0 &&
                !Carried.TryMoveCashTo(attacker.Carried, Carried.Cash))
                throw new InvalidOperationException("The killer cannot receive the carried cash.");

            Health -= appliedDamage;
            LifeScore.RecordHit(attacker == null ? null : attacker.Score, Score, appliedDamage, lethal);
            if (lethal) Carried.Clear();
            return appliedDamage;
        }

        public bool TryRespawn()
        {
            if (IsAlive) return false;
            Health = MaxHealth;
            return true;
        }
    }
}
