using IdleAGI.Runtime.Feedback;
using UnityEngine;
using UnityEngine.UIElements;

namespace IdleAGI.Runtime.UI
{
    /// <summary>
    /// Hosts the UI Toolkit panel. Creates the panel at runtime (no scene or asset wiring needed),
    /// scales the 360x640 virtual canvas by whole numbers for crisp pixels, and refreshes the views.
    /// </summary>
    [RequireComponent(typeof(GameBootstrap))]
    public sealed class GameUI : MonoBehaviour
    {
        public const int VirtualWidth = 360;
        public const int VirtualHeight = 640;

        private const string LayoutPath = "IdleAGI/MainScreen";
        private const string ThemePath = "IdleAGI/RuntimeTheme";

        // Numbers are redrawn 10x per second; player actions redraw immediately.
        private const float RefreshInterval = 0.1f;

        private PanelSettings _panelSettings;
        private MainScreenPresenter _presenter;
        private Vector2Int _lastScreenSize;
        private float _refreshTimer;

        private void Start()
        {
            _panelSettings = ScriptableObject.CreateInstance<PanelSettings>();
            _panelSettings.name = "IdleAGI Panel";
            _panelSettings.themeStyleSheet = Resources.Load<ThemeStyleSheet>(ThemePath);
            _panelSettings.scaleMode = PanelScaleMode.ConstantPixelSize;
            UpdateScale();

            VisualTreeAsset layout = Resources.Load<VisualTreeAsset>(LayoutPath);
            if (layout == null || _panelSettings.themeStyleSheet == null)
            {
                Debug.LogError("IdleAGI UI assets missing from Resources/" + LayoutPath + " or " + ThemePath);
                enabled = false;
                return;
            }

            // Configure while inactive so UIDocument builds the tree once, with everything set.
            var host = new GameObject("UI");
            host.SetActive(false);
            host.transform.SetParent(transform, false);
            var document = host.AddComponent<UIDocument>();
            document.panelSettings = _panelSettings;
            document.visualTreeAsset = layout;
            host.SetActive(true);

            EnsureAudioListener();
            _presenter = new MainScreenPresenter(
                GetComponent<GameBootstrap>(),
                document.rootVisualElement,
                new UiPreferences(),
                new SfxPlayer(gameObject),
                new Haptics());
            _presenter.Refresh();
        }

        private void Update()
        {
            if (_presenter == null)
            {
                return;
            }

            UpdateScale();
            _presenter.Tick(Time.unscaledDeltaTime);

            _refreshTimer += Time.unscaledDeltaTime;
            if (_refreshTimer >= RefreshInterval)
            {
                _refreshTimer = 0f;
                _presenter.Refresh();
            }
        }

        private void OnDestroy()
        {
            _presenter?.Dispose();
            if (_panelSettings != null)
            {
                Destroy(_panelSettings);
            }
        }

        // Sound needs a listener; the template camera has one, but the game must not depend on the scene.
        private void EnsureAudioListener()
        {
            if (FindAnyObjectByType<AudioListener>() == null)
            {
                gameObject.AddComponent<AudioListener>();
            }
        }

        /// <summary>
        /// Largest whole-number scale that fits (GDD: integer-scaled, letterboxed).
        /// Screens smaller than 360x640 (small editor Game views) fall back to a fractional fit.
        /// </summary>
        private void UpdateScale()
        {
            var size = new Vector2Int(Screen.width, Screen.height);
            if (size == _lastScreenSize)
            {
                return;
            }

            _lastScreenSize = size;
            float fit = Mathf.Min(size.x / (float)VirtualWidth, size.y / (float)VirtualHeight);
            _panelSettings.scale = fit >= 1f ? Mathf.Floor(fit) : Mathf.Max(fit, 0.1f);
        }
    }
}
