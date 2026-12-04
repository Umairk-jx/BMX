using System;
using System.Collections.Generic;

namespace BMX.Gameplay.Race
{
    /// <summary>
    /// Race order: finished racers in finish order, then the rest by distance (furthest first).
    /// Re-sorts every N ticks with an allocation-free stable insertion sort; raises <see cref="PositionChanged"/> per moved racer.
    /// </summary>
    public sealed class PositionTracker
    {
        private readonly List<IRacer> _order = new List<IRacer>();
        private readonly List<IRacer> _previous = new List<IRacer>();
        private readonly List<IRacer> _finished = new List<IRacer>();
        private readonly int _sortInterval;
        private int _ticksSinceSort;

        public PositionTracker(int sortInterval)
        {
            _sortInterval = Math.Max(1, sortInterval);
        }

        public int Count => _order.Count;

        /// <summary>Racer and its new 1-based position.</summary>
        public event Action<IRacer, int> PositionChanged;

        public void Register(IRacer racer)
        {
            if (racer == null) throw new ArgumentNullException(nameof(racer));
            if (_order.Contains(racer)) return;

            _order.Add(racer);
            _previous.Add(racer);
            Sort();
        }

        /// <summary>1-based position, or 0 if the racer is not registered.</summary>
        public int PositionOf(IRacer racer) => _order.IndexOf(racer) + 1;

        public IRacer RacerAt(int position) => _order[position - 1];

        /// <summary>Locks the racer's place ahead of everyone still racing. Re-sorts immediately.</summary>
        public void MarkFinished(IRacer racer)
        {
            if (!_order.Contains(racer) || _finished.Contains(racer)) return;

            _finished.Add(racer);
            Sort();
        }

        public bool HasFinished(IRacer racer) => _finished.Contains(racer);

        /// <summary>Clears finish order (restart) and re-sorts by distance.</summary>
        public void Reset()
        {
            _finished.Clear();
            _ticksSinceSort = 0;
            Sort();
        }

        public void Tick()
        {
            if (++_ticksSinceSort < _sortInterval) return;

            Sort();
        }

        private void Sort()
        {
            _ticksSinceSort = 0;
            for (int i = 0; i < _order.Count; i++) _previous[i] = _order[i];

            for (int i = 1; i < _order.Count; i++)
            {
                IRacer racer = _order[i];
                int j = i - 1;
                while (j >= 0 && IsAhead(racer, _order[j]))
                {
                    _order[j + 1] = _order[j];
                    j--;
                }

                _order[j + 1] = racer;
            }

            if (PositionChanged == null) return;

            for (int i = 0; i < _order.Count; i++)
                if (!ReferenceEquals(_order[i], _previous[i])) PositionChanged(_order[i], i + 1);
        }

        private bool IsAhead(IRacer a, IRacer b)
        {
            int finishA = _finished.IndexOf(a);
            int finishB = _finished.IndexOf(b);
            if (finishA >= 0 || finishB >= 0)
                return finishA >= 0 && (finishB < 0 || finishA < finishB);

            return a.Distance > b.Distance;
        }
    }
}
