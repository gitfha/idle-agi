using System;

namespace IdleAGI.Core.Simulation
{
    /// <summary>Randomness behind an interface, so tests and the balance simulator can be repeated exactly.</summary>
    public interface IRandomSource
    {
        /// <summary>A number in [0, 1).</summary>
        double NextDouble();
    }

    public sealed class SystemRandomSource : IRandomSource
    {
        private readonly Random _random;

        public SystemRandomSource()
        {
            _random = new Random();
        }

        public SystemRandomSource(int seed)
        {
            _random = new Random(seed);
        }

        public double NextDouble()
        {
            return _random.NextDouble();
        }
    }
}
