using System;
using UnityEngine.UIElements;

namespace IdleAGI.Runtime.UI
{
    /// <summary>Settings menu. Developer tools only exist in the editor and development builds.</summary>
    public sealed class MenuPopupView
    {
        private readonly VisualElement _overlay;
        private readonly Toggle _scientific;

        public MenuPopupView(VisualElement root)
        {
            _overlay = root.Q<VisualElement>("menu-popup");
            _scientific = root.Q<Toggle>("scientific-toggle");
            _scientific.RegisterValueChangedCallback(evt => ScientificChanged?.Invoke(evt.newValue));
            root.Q<Button>("menu-close").clicked += Hide;

            root.Q<Button>("dev-compute").clicked += () => DevGrantCompute?.Invoke();
            root.Q<Button>("dev-offline").clicked += () => DevSimulateAway?.Invoke();
            Button reset = root.Q<Button>("dev-reset");
            reset.clicked += () => OnResetClicked(reset);

#if !(UNITY_EDITOR || DEVELOPMENT_BUILD)
            root.Q<VisualElement>("dev-tools").style.display = DisplayStyle.None;
#endif
        }

        public event Action<bool> ScientificChanged;

        public event Action DevGrantCompute;

        public event Action DevSimulateAway;

        public event Action DevReset;

        public void Show(bool scientific)
        {
            _scientific.SetValueWithoutNotify(scientific);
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
