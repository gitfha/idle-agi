using System;
using System.Collections.Generic;
using IdleAGI.Core.Content;

namespace IdleAGI.Core.Simulation
{
    /// <summary>A buff that is currently running.</summary>
    public sealed class ActiveBuff
    {
        public ActiveBuff(BuffDefinition definition)
        {
            Definition = definition;
            RemainingSeconds = definition.DurationSeconds;
        }

        public BuffDefinition Definition { get; }

        public double RemainingSeconds { get; internal set; }
    }

    /// <summary>
    /// The running timed buffs. Different buffs stack multiplicatively (the base for late-game combos);
    /// getting a buff that is already running restarts its timer instead of stacking it with itself.
    /// Not saved: buffs last seconds, and they expire while the app is closed.
    /// </summary>
    public sealed class Buffs
    {
        private readonly List<ActiveBuff> _active = new List<ActiveBuff>();

        public IReadOnlyList<ActiveBuff> Active => _active;

        public void Add(BuffDefinition definition)
        {
            foreach (ActiveBuff buff in _active)
            {
                if (buff.Definition.Id == definition.Id)
                {
                    buff.RemainingSeconds = definition.DurationSeconds;
                    return;
                }
            }

            _active.Add(new ActiveBuff(definition));
        }

        public double Multiplier(BuffTarget target)
        {
            double multiplier = 1d;
            foreach (ActiveBuff buff in _active)
            {
                if (buff.Definition.Target == target)
                {
                    multiplier *= buff.Definition.Multiplier;
                }
            }

            return multiplier;
        }

        public void Advance(double seconds)
        {
            for (int i = _active.Count - 1; i >= 0; i--)
            {
                _active[i].RemainingSeconds -= seconds;
                if (_active[i].RemainingSeconds <= 0d)
                {
                    _active.RemoveAt(i);
                }
            }
        }

        public void Clear()
        {
            _active.Clear();
        }
    }

    /// <summary>A paper floating on screen, waiting to be tapped.</summary>
    public sealed class PaperDrop
    {
        internal PaperDrop(double windowSeconds)
        {
            WindowSeconds = windowSeconds;
            RemainingSeconds = windowSeconds;
        }

        public double WindowSeconds { get; }

        public double RemainingSeconds { get; internal set; }

        /// <summary>0 when it appears, 1 when it disappears: drives the floating animation.</summary>
        public double Progress => 1d - Math.Max(0d, RemainingSeconds) / WindowSeconds;
    }

    /// <summary>What collecting a paper gave the player.</summary>
    public readonly struct PaperResult
    {
        public PaperResult(PaperOutcomeDefinition outcome, double amount)
        {
            Outcome = outcome;
            Amount = amount;
        }

        public PaperOutcomeDefinition Outcome { get; }

        /// <summary>Currency granted for lump outcomes; 0 for buffs.</summary>
        public double Amount { get; }
    }
}
