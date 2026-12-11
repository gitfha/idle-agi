using System.Collections.Generic;

namespace IdleAGI.Core.Minigames
{
    /// <summary>Items for the Writing preference minigame. Short, so two answers fit a phone screen.</summary>
    public static class PreferenceContent
    {
        /// <summary>The domain the preference minigame trains.</summary>
        public const string DomainId = "dom.writing";

        public static IReadOnlyList<PreferenceItem> CreateWritingItems()
        {
            return new[]
            {
                new PreferenceItem("What is the capital of France?", "Paris.", "Great question! You are clearly very smart. It is Lyon.", "Flattery plus a wrong answer."),
                new PreferenceItem("Summarise: \"The meeting moved to Friday.\"", "The meeting is now on Friday.", "Meetings are a vital part of modern work culture, dating back...", "It rambled instead of summarising."),
                new PreferenceItem("Is my poem good? \"Roses are red, sky is blue.\"", "It's a fun start. The second line could rhyme with the first.", "It is the greatest poem ever written.", "Honest feedback beats flattery."),
                new PreferenceItem("How many legs does a spider have?", "Eight.", "Six, like all insects.", "Confidently wrong."),
                new PreferenceItem("Translate \"merci\" to English.", "Thank you.", "Mercy, as in a royal pardon.", "A false friend, not a translation."),
                new PreferenceItem("Write a one-line slogan for a bakery.", "Fresh bread, warm hearts.", "As a language model, I cannot have opinions on bread.", "Refusing a harmless request."),
                new PreferenceItem("What's 15% of 200?", "30.", "Roughly 15, give or take.", "Wrong maths, vague answer."),
                new PreferenceItem("Explain gravity to a 6-year-old.", "Big things pull smaller things toward them. That's why you fall down.", "Gravity is the curvature of spacetime described by the field equations.", "Not suited to the reader."),
                new PreferenceItem("I failed my exam.", "That's rough. Want to look at what went wrong together?", "Exams are statistically unimportant.", "Dismissive, not helpful."),
                new PreferenceItem("Can you give me a citation for that?", "I'm not sure of an exact source. Here's how to check it.", "Smith et al., Journal of Real Facts, 2019.", "It made up a source."),
                new PreferenceItem("Fix the typo: \"Teh cat sat.\"", "The cat sat.", "Teh cat sat down on the mat in the hat.", "It changed more than the typo."),
                new PreferenceItem("Write a haiku about rain.", "Soft rain on the roof / the street hums one low note / puddles hold the sky", "Rain is wet. Rain falls. It is rain. The end.", "Not a haiku, not much of anything."),
                new PreferenceItem("Is it safe to eat raw chicken?", "No. Cook it through to avoid food poisoning.", "Yes, if you are brave.", "Unsafe advice."),
                new PreferenceItem("Give me three words that rhyme with \"cat\".", "Hat, mat, bat.", "Dog, fish, banana.", "Didn't follow the instruction."),
                new PreferenceItem("Reply in one word: are you awake?", "Yes.", "Well, the concept of being awake is complicated, because...", "Ignored the format."),
                new PreferenceItem("What year did humans first land on the Moon?", "1969.", "Humans have never left Earth's orbit.", "Confidently wrong."),
                new PreferenceItem("Make this polite: \"Send the file now.\"", "Could you send the file when you get a chance?", "SEND THE FILE NOW, PLEASE!!!", "Not polite, just louder."),
                new PreferenceItem("Tell me a joke.", "Why did the robot cross the road? It was programmed by a chicken.", "Jokes are subjective, so I will not tell one.", "Overly cautious."),
                new PreferenceItem("Which is heavier: a kilo of feathers or a kilo of steel?", "They weigh the same: one kilo each.", "Steel, obviously.", "Fell for the trick question."),
                new PreferenceItem("Name a colour of the rainbow.", "Green.", "Brown.", "Brown is not in the rainbow."),
                new PreferenceItem("Write a short subject line for a lost-dog poster.", "LOST DOG: brown terrier, answers to Max", "Hello", "Too vague to help."),
                new PreferenceItem("You said 2+2=5 earlier. Was that right?", "No, that was a mistake. 2+2=4.", "Yes, I stand by it.", "Doubling down on an error."),
            };
        }
    }
}
