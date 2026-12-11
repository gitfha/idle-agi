using System;
using System.Collections.Generic;
using IdleAGI.Core.Simulation;

namespace IdleAGI.Core.Minigames
{
    /// <summary>
    /// "Pick the better answer": the player rates pairs of model answers, like human feedback for RL.
    /// A few timed rounds; a timeout counts as a wrong pick. Score = correct picks / rounds.
    /// </summary>
    public sealed class PreferenceGame
    {
        private readonly List<PreferenceItem> _items;
        private readonly bool[] _goodOnLeft;

        public PreferenceGame(IReadOnlyList<PreferenceItem> pool, IRandomSource random, int rounds = 5, double secondsPerRound = 6d)
        {
            if (pool == null || pool.Count == 0)
            {
                throw new ArgumentException("The preference game needs at least one item.", nameof(pool));
            }

            if (random == null)
            {
                throw new ArgumentNullException(nameof(random));
            }

            if (rounds <= 0 || secondsPerRound <= 0d)
            {
                throw new ArgumentException("Rounds and seconds per round must be positive.");
            }

            SecondsPerRound = secondsPerRound;
            _items = PickDistinct(pool, Math.Min(rounds, pool.Count), random);
            _goodOnLeft = new bool[_items.Count];
            for (int i = 0; i < _goodOnLeft.Length; i++)
            {
                _goodOnLeft[i] = random.NextDouble() < 0.5d;
            }

            TimeLeft = secondsPerRound;
        }

        public int Rounds => _items.Count;

        /// <summary>The current round, 0-based. Equals Rounds once finished.</summary>
        public int RoundIndex { get; private set; }

        public int Correct { get; private set; }

        public bool IsFinished => RoundIndex >= Rounds;

        public double SecondsPerRound { get; }

        public double TimeLeft { get; private set; }

        /// <summary>Share of the round's time left, 1 to 0 (for a timer bar).</summary>
        public double TimeShare => TimeLeft / SecondsPerRound;

        public double Score => Rounds == 0 ? 0d : Correct / (double)Rounds;

        public PreferenceItem Current => IsFinished ? null : _items[RoundIndex];

        public string LeftAnswer => IsFinished ? string.Empty : (_goodOnLeft[RoundIndex] ? Current.Good : Current.Bad);

        public string RightAnswer => IsFinished ? string.Empty : (_goodOnLeft[RoundIndex] ? Current.Bad : Current.Good);

        public bool GoodIsLeft => !IsFinished && _goodOnLeft[RoundIndex];

        /// <summary>Picks an answer for the current round. Returns whether it was the good one.</summary>
        public bool Answer(bool left)
        {
            if (IsFinished)
            {
                return false;
            }

            bool correct = left == _goodOnLeft[RoundIndex];
            if (correct)
            {
                Correct++;
            }

            NextRound();
            return correct;
        }

        /// <summary>Runs the round's clock. Returns true if the round just timed out (counted as wrong).</summary>
        public bool Tick(double deltaSeconds)
        {
            if (IsFinished || deltaSeconds <= 0d)
            {
                return false;
            }

            TimeLeft -= deltaSeconds;
            if (TimeLeft > 0d)
            {
                return false;
            }

            NextRound();
            return true;
        }

        private void NextRound()
        {
            RoundIndex++;
            TimeLeft = SecondsPerRound;
        }

        private static List<PreferenceItem> PickDistinct(IReadOnlyList<PreferenceItem> pool, int count, IRandomSource random)
        {
            var left = new List<PreferenceItem>(pool);
            var picked = new List<PreferenceItem>(count);
            for (int i = 0; i < count; i++)
            {
                int index = Math.Min(left.Count - 1, (int)(random.NextDouble() * left.Count));
                picked.Add(left[index]);
                left.RemoveAt(index);
            }

            return picked;
        }
    }
}
