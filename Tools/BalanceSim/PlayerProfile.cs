using System.Collections.Generic;

namespace IdleAGI.BalanceSim
{
    /// <summary>How a simulated player plays: when they open the app, for how long, how much they tap.</summary>
    public sealed class PlayerProfile
    {
        public string Name { get; set; } = "";

        public string Description { get; set; } = "";

        /// <summary>Session start times within a day, in hours (e.g. 8.0 = 08:00).</summary>
        public double[] SessionStartHours { get; set; } = new double[0];

        public double SessionMinutes { get; set; }

        /// <summary>Taps per second while tapping.</summary>
        public int TapsPerSecond { get; set; }

        /// <summary>How long they tap at the start of each session; the rest of the session is buying and watching.</summary>
        public double TapSecondsPerSession { get; set; }

        public int Days { get; set; }

        /// <summary>Plays one training activity at most this often (seconds of play time); 0 = never.</summary>
        public double MinigameIntervalSeconds { get; set; }

        /// <summary>Share of minigame rounds the player gets right.</summary>
        public double MinigameScore { get; set; } = 0.8;

        public static IReadOnlyList<PlayerProfile> All()
        {
            return new[]
            {
                new PlayerProfile
                {
                    Name = "active",
                    Description = "One 2-hour sitting, tapping 6/s for the first 10 minutes of every 15, a minigame every 5 min (80% right)",
                    SessionStartHours = new[] { 0.0 },
                    SessionMinutes = 120,
                    TapsPerSecond = 6,
                    TapSecondsPerSession = -1, // special: handled as a tapping duty cycle
                    Days = 1,
                    MinigameIntervalSeconds = 300,
                },
                new PlayerProfile
                {
                    Name = "engaged",
                    Description = "10 sessions a day (08:00-21:30), 5 min each, tapping 5/s for 90 s, one minigame per session (80% right)",
                    SessionStartHours = new[] { 8.0, 9.5, 11.0, 12.5, 14.0, 15.5, 17.0, 18.5, 20.0, 21.5 },
                    SessionMinutes = 5,
                    TapsPerSecond = 5,
                    TapSecondsPerSession = 90,
                    Days = 30,
                    MinigameIntervalSeconds = 300,
                },
                new PlayerProfile
                {
                    Name = "casual",
                    Description = "6 sessions a day (08:00-23:00), 3 min each, tapping 3/s for 45 s, no minigames",
                    SessionStartHours = new[] { 8.0, 11.0, 14.0, 17.0, 20.0, 23.0 },
                    SessionMinutes = 3,
                    TapsPerSecond = 3,
                    TapSecondsPerSession = 45,
                    Days = 30,
                },
            };
        }
    }
}
