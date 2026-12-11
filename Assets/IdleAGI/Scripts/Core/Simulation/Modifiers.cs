using System.Collections.Generic;
using IdleAGI.Core.Content;

namespace IdleAGI.Core.Simulation
{
    /// <summary>
    /// The combined effect of everything that multiplies output: purchased upgrades now, and
    /// breakthroughs, timed buffs and Legacy perks later. Multipliers stack multiplicatively;
    /// tap shares add up.
    /// </summary>
    public sealed class Modifiers
    {
        private readonly Dictionary<string, double> _generator = new Dictionary<string, double>();
        private readonly Dictionary<GeneratorTrack, double> _track = new Dictionary<GeneratorTrack, double>();

        public Modifiers(IEnumerable<UpgradeEffect> effects)
        {
            TapMultiplier = 1d;
            IntelligenceMultiplier = 1d;
            PaperFrequency = 1d;
            foreach (UpgradeEffect effect in effects)
            {
                switch (effect.Kind)
                {
                    case UpgradeEffectKind.GeneratorMultiplier:
                        _generator[effect.GeneratorId] = Get(_generator, effect.GeneratorId) * effect.Value;
                        break;
                    case UpgradeEffectKind.TrackMultiplier:
                        _track[effect.Track] = Get(_track, effect.Track) * effect.Value;
                        break;
                    case UpgradeEffectKind.TapMultiplier:
                        TapMultiplier *= effect.Value;
                        break;
                    case UpgradeEffectKind.TapShareOfComputePerSecond:
                        TapShareOfComputePerSecond += effect.Value;
                        break;
                    case UpgradeEffectKind.IntelligenceMultiplier:
                        IntelligenceMultiplier *= effect.Value;
                        break;
                    case UpgradeEffectKind.PaperFrequency:
                        PaperFrequency *= effect.Value;
                        break;
                }
            }
        }

        public double TapMultiplier { get; }

        public double TapShareOfComputePerSecond { get; }

        /// <summary>Product of all Intelligence multipliers (breakthroughs).</summary>
        public double IntelligenceMultiplier { get; }

        /// <summary>How many times as often papers drop.</summary>
        public double PaperFrequency { get; }

        public double ForGenerator(GeneratorDefinition generator)
        {
            return Get(_generator, generator.Id) * Get(_track, generator.Track);
        }

        private static double Get<TKey>(Dictionary<TKey, double> map, TKey key)
        {
            return map.TryGetValue(key, out double value) ? value : 1d;
        }
    }
}
