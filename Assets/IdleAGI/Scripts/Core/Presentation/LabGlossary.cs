using System;
using System.Collections.Generic;

namespace IdleAGI.Core.Presentation
{
    public static class LabGlossary
    {
        public static IReadOnlyList<(string Term, string Topic, string Meaning)> Entries { get; } = Array.AsReadOnly(new[]
        {
            ("FLOP", "COMPUTE", "One floating-point operation, such as multiplying two decimal numbers. FLOP/s tells you how many operations your hardware performs each second."),
            ("Lifetime compute", "LAB", "All the compute your lab has earned, including what you spent or sent to training. Spending never takes away Intelligence or milestones."),
            ("Intelligence", "LAB", "Your model's overall progress. It grows with lifetime compute. Each extra point takes more work, so look for breakthroughs that multiply Intelligence."),
            ("Funding", "SHOP", "Investors send money as your Intelligence grows. Products add revenue. Spend Funding on hardware and staff in Upgrades."),
            ("Research points", "SHOP", "Researchers generate RP. Spend them on techniques and breakthroughs in Upgrades under Research."),
            ("Breakthrough", "ARCHIVE", "A discovery that improves your lab. REAL cards describe published work. SPECULATIVE cards imagine what might come next."),
            ("Benchmark", "SKILL", "A test of one skill. When your model reaches the top score, the test is saturated and the next test in that domain takes over."),
            ("Reinforcement learning", "TRAINING", "RL uses part of your hardware output to improve specific skills. The compute still counts toward Intelligence. Taps go straight to your bank."),
            ("Focus", "TRAINING", "Each open domain gets a share of RL based on its weight. Raising one weight reduces the share available to the others."),
            ("Freshness", "PRACTICE", "Repeated rounds give smaller practice rewards. Take a break to let freshness recover, even while the game is closed."),
            ("Counter-launch", "RIVALS", "Spend Funding to end a catch-up challenge immediately. Focus training to shorten the penalty for free, or beat the rival's score for a bonus.")
        });
    }
}
