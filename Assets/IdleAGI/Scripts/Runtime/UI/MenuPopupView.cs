using System;
using IdleAGI.Core.Presentation;
using UnityEngine.UIElements;

namespace IdleAGI.Runtime.UI
{
    /// <summary>Settings menu. Developer tools only exist in the editor and development builds.</summary>
    public sealed class MenuPopupView
    {
        private readonly VisualElement _overlay;
        private readonly Toggle _scientific;
        private readonly Toggle _sound;
        private readonly Toggle _haptics;
        private readonly Button _rivalMode;
        private readonly Button _reset;
        private GameText _language = GameText.English;
        private bool _confirmReset;
        private IVisualElementScheduledItem _resetTimer;
        private readonly Button _english, _german, _automatic;

        public MenuPopupView(VisualElement root)
        {
            _english = root.Q<Button>("language-en");
            _german = root.Q<Button>("language-de");
            _automatic = root.Q<Button>("language-auto");
            _english.clicked += () => LanguageChanged?.Invoke("en");
            _german.clicked += () => LanguageChanged?.Invoke("de");
            _automatic.clicked += () => LanguageChanged?.Invoke("auto");
            _overlay = root.Q<VisualElement>("menu-popup");
            _scientific = root.Q<Toggle>("scientific-toggle");
            _scientific.RegisterValueChangedCallback(evt => ScientificChanged?.Invoke(evt.newValue));
            _sound = root.Q<Toggle>("sound-toggle");
            _sound.RegisterValueChangedCallback(evt => SoundChanged?.Invoke(evt.newValue));
            _haptics = root.Q<Toggle>("haptics-toggle");
            _haptics.RegisterValueChangedCallback(evt => HapticsChanged?.Invoke(evt.newValue));
            root.Q<Button>("menu-close").clicked += Hide;

            root.Q<Button>("dev-compute").clicked += () => DevGrantCompute?.Invoke();
            root.Q<Button>("dev-paper").clicked += () => DevSpawnPaper?.Invoke();
            root.Q<Button>("dev-offline").clicked += () => DevSimulateAway?.Invoke();
            root.Q<Button>("dev-rival").clicked += () => DevStartRival?.Invoke();
            _rivalMode = root.Q<Button>("dev-rival-mode");
            _rivalMode.clicked += () => DevToggleRivalMode?.Invoke();
            _reset = root.Q<Button>("dev-reset");
            _reset.clicked += OnResetClicked;

#if !(UNITY_EDITOR || DEVELOPMENT_BUILD)
            root.Q<VisualElement>("dev-tools").style.display = DisplayStyle.None;
#endif
        }

        public event Action<string> LanguageChanged;

        public void SelectLanguage(string code, GameText language)
        {
            _language = language;
            CancelReset();
            _english.EnableInClassList("section--selected", code == "en");
            _german.EnableInClassList("section--selected", code == "de");
            _automatic.EnableInClassList("section--selected", code == "auto");
        }

        public event Action<bool> ScientificChanged;

        public event Action<bool> SoundChanged;

        public event Action<bool> HapticsChanged;

        public event Action DevGrantCompute;

        public event Action DevSpawnPaper;

        public event Action DevSimulateAway;

        public event Action DevReset;

        public event Action DevStartRival;

        public event Action DevToggleRivalMode;

        /// <summary>Shows which rival version runs (both are to be playtested).</summary>
        public void SetRivalMode(bool catchUp)
        {
            _rivalMode.text = catchUp ? _language.Pick("Rival mode: catch-up", "Wettbewerb · Aufholen")
                : _language.Pick("Rival mode: debuff", "Wettbewerb · Abzug");
        }

        public void Show(UiPreferences preferences)
        {
            _scientific.SetValueWithoutNotify(preferences.Scientific);
            _sound.SetValueWithoutNotify(preferences.Sound);
            _haptics.SetValueWithoutNotify(preferences.Haptics);
            _overlay.RemoveFromClassList("hidden");
        }

        public void Hide()
        {
            CancelReset();
            _overlay.AddToClassList("hidden");
        }

        // Two-step confirm so a stray tap cannot wipe progress.
        private void OnResetClicked()
        {
            if (_confirmReset)
            {
                CancelReset();
                DevReset?.Invoke();
                return;
            }

            _confirmReset = true;
            _reset.text = _language.Pick("Tap again to reset", "Zum Löschen erneut tippen");
            _resetTimer = _reset.schedule.Execute(CancelReset).StartingIn(3000);
        }

        private void CancelReset()
        {
            _resetTimer?.Pause();
            _resetTimer = null;
            _confirmReset = false;
            _reset.text = _language.Pick("Reset save", "Spielstand löschen");
        }
    }
}
