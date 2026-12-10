using System;

namespace IdleAGI.Core.Simulation
{
    /// <summary>
    /// Token bucket that caps taps per second (GDD: tap rate capped at 20/s) while still
    /// allowing a burst of simultaneous multi-finger taps.
    /// </summary>
    public sealed class TapLimiter
    {
        private readonly double _capacity;
        private readonly double _refillPerSecond;
        private double _tokens;

        public TapLimiter(int maxTapsPerSecond)
        {
            if (maxTapsPerSecond <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(maxTapsPerSecond));
            }

            _capacity = maxTapsPerSecond;
            _refillPerSecond = maxTapsPerSecond;
            _tokens = _capacity;
        }

        public void Advance(double deltaSeconds)
        {
            if (deltaSeconds > 0d)
            {
                _tokens = Math.Min(_capacity, _tokens + deltaSeconds * _refillPerSecond);
            }
        }

        public bool TryConsume()
        {
            if (_tokens < 1d)
            {
                return false;
            }

            _tokens -= 1d;
            return true;
        }
    }
}
