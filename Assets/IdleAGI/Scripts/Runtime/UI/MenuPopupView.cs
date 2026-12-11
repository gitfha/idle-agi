using System;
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

        public MenuPopupView(VisualElement root)
        {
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
            Button reset = root.Q<Button>("dev-reset");
            reset.clicked += () => OnResetClicked(reset);

#if !(UNITY_EDITOR || DEVELOPMENT_BUILD)
            root.Q<VisualElement>("dev-tools").style.display = DisplayStyle.None;
#endif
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
            _rivalMode.text = catchUp ? "Rival mode: catch-up" : "Rival mode: debuff";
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
            _overlay.AddToClassList("hidden");
        }

        // Two-step confirm so a stray tap cannot wipe progress.
        private void OnResetClicked(Button reset)
        {
            if (reset.text == "Tap again to reset")
            {
                reset.text = "Reset save";
                DevReset?.Invoke();
                return;
            }

            reset.text = "Tap again to reset";
            reset.schedule.Execute(() => reset.text = "Reset save").ExecuteLater(3000);
        }
    }
}
