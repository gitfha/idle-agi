using System;

namespace IdleAGI.Core.Minigames
{
    /// <summary>One round of the preference minigame: a prompt, a good answer and a worse one.</summary>
    public sealed class PreferenceItem
    {
        public PreferenceItem(string prompt, string good, string bad, string lesson, string referencePixels = null)
        {
            if (string.IsNullOrEmpty(prompt) || string.IsNullOrEmpty(good) || string.IsNullOrEmpty(bad))
            {
                throw new ArgumentException("A preference item needs a prompt and two answers.");
            }

            Prompt = prompt;
            ReferencePixels = referencePixels;
            Good = good;
            Bad = bad;
            Lesson = lesson ?? string.Empty;
        }

        public string ReferencePixels { get; }

        public string Prompt { get; }

        /// <summary>The answer a careful rater prefers.</summary>
        public string Good { get; }

        public string Bad { get; }

        /// <summary>Why the bad answer is bad, shown after a wrong pick (e.g. "Flattery is not help.").</summary>
        public string Lesson { get; }
    }
}
