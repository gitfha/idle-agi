using IdleAGI.Core.Presentation;
using UnityEngine.UIElements;

namespace IdleAGI.Runtime.UI
{
    // Static chrome. Dynamic labels belong to the views that own their state.
    internal static class InterfaceLabels
    {
        public static void Apply(VisualElement root, GameText language)
        {
            void Set(string name, string english, string german) =>
                ((TextElement)root.Q(name)).text = language.Pick(english, german);

            Set("menu-button", "MENU", "MENÜ");
            Set("menu-caption", "Menu", "Menü");
            Set("menu-close", "Close", "Schließen");
            Set("dev-caption", "Developer", "Entwicklung");
            Set("dev-compute", "Compute and Funding x10", "Rechenarbeit und Budget ×10");
            Set("dev-paper", "Spawn paper", "Studie anzeigen");
            Set("dev-offline", "Simulate 1 h away", "1 Stunde Abwesenheit simulieren");
            Set("dev-rival", "Start rival event", "Wettbewerb starten");
            Set("intel-caption", "INTELLIGENCE", "INTELLIGENZ");
            Set("funding-caption", "FUNDING", "BUDGET");
            Set("compute-caption", "COMPUTE", "RECHENARBEIT");
            Set("research-caption", "RESEARCH", "FORSCHUNG");
            Set("training-caption", "REINFORCEMENT LEARNING", "BESTÄRKENDES LERNEN");
            Set("focus-caption", "FOCUS", "FOKUS");
            Set("minigame-play", "Play", "Spielen");
            Set("mg-close", "Done", "Fertig");
            Set("archive-cards", "Discoveries", "Entdeckungen");
            Set("archive-milestones", "Milestones", "Meilensteine");
            Set("archive-glossary", "Glossary", "Glossar");
            Set("offline-caption", "Welcome back", "Willkommen zurück");
            Set("offline-collect", "Collect", "Abholen");
            Set("archive-note", "Saved to the Archive.", "Im Archiv gespeichert.");
            Set("eureka-close", "Continue", "Weiter");
            Set("story-later", "Later", "Später");
            Set("rival-caption", "RIVAL NEWS", "KONKURRENZ");
            Set("rival-training", "Go to Training", "Zum Training");
            root.Q<Toggle>("scientific-toggle").label = language.Pick("Scientific notation", "Exponentialschreibweise");
            root.Q<Toggle>("sound-toggle").label = language.Pick("Sound", "Ton");
        }
    }
}
