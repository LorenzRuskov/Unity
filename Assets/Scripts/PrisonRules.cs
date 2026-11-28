using System;
using System.Collections.Generic;

namespace PrisonMobile
{
    public sealed class CellAssignments
    {
        public const int CapacityPerCell = 2;
        private readonly int[] occupancy;
        private readonly Dictionary<ulong, int> cellsByPlayer = new Dictionary<ulong, int>();

        public CellAssignments(int cellCount)
        {
            if (cellCount < 1) throw new ArgumentOutOfRangeException("cellCount");
            occupancy = new int[cellCount];
        }

        // Process admissions and departures on the authoritative game thread.
        public bool TryAssign(ulong playerId, out int cell)
        {
            if (cellsByPlayer.TryGetValue(playerId, out cell)) return true;

            for (cell = 0; cell < occupancy.Length; cell++)
            {
                if (occupancy[cell] >= CapacityPerCell) continue;

                cellsByPlayer.Add(playerId, cell);
                occupancy[cell]++;
                return true;
            }

            cell = -1;
            return false;
        }

        public bool Release(ulong playerId)
        {
            int cell;
            if (!cellsByPlayer.TryGetValue(playerId, out cell)) return false;

            cellsByPlayer.Remove(playerId);
            occupancy[cell]--;
            return true;
        }
    }

    public sealed class LifeScore
    {
        public int Eliminations { get; private set; }
        public long DamageDealt { get; private set; }
        public long DamageTaken { get; private set; }

        // Call after health has been updated, using only damage actually applied.
        public static void RecordHit(LifeScore attacker, LifeScore target, int appliedDamage, bool eliminated)
        {
            if (target == null) throw new ArgumentNullException("target");
            if (appliedDamage <= 0) return;

            target.DamageTaken += appliedDamage;
            if (attacker != null && attacker != target)
            {
                attacker.DamageDealt += appliedDamage;
                if (eliminated) attacker.Eliminations++;
            }

            if (eliminated)
            {
                target.Eliminations = 0;
                target.DamageDealt = 0;
                target.DamageTaken = 0;
            }
        }
    }
}
