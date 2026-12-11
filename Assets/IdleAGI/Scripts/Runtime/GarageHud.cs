using UnityEngine;

namespace IdleAGI.Runtime
{
    /// <summary>One pixel buffer, shared viewport for rendering and input, no prefab dependencies.</summary>
    public sealed class GarageHud : MonoBehaviour
    {
        private readonly GarageScreen _screen = new GarageScreen();
        private Texture2D _room;
        private Texture2D _overlay;
        private AudioSource _audio;
        private AudioClip _tap, _buy, _discovery;
        private float _nextFrame;
        private Rect _viewport;

        private void Awake()
        {
            _room = Resources.Load<Texture2D>("Garage");
            _overlay = new Texture2D(PixelCanvas.Width, PixelCanvas.Height, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
            };

            if (FindAnyObjectByType<AudioListener>() == null)
            {
                gameObject.AddComponent<AudioListener>();
            }
            _audio = gameObject.AddComponent<AudioSource>();
            _audio.playOnAwake = false;
            _tap = Chirp(0.07f, 480, 720);
            _buy = Chirp(0.16f, 660, 990);
            _discovery = Chirp(0.4f, 523, 784, 1047, 1319);
        }

        private static AudioClip Chirp(float duration, params int[] notes)
        {
            const int rate = 22050;
            var samples = new float[(int)(rate * duration)];
            int length = samples.Length / notes.Length;
            for (int i = 0; i < length * notes.Length; i++)
            {
                float t = (i % length) / (float)length;
                float phase = 2 * Mathf.PI * notes[i / length] * (i % length) / rate;
                samples[i] = 0.13f * Mathf.Sin(Mathf.PI * t) * Mathf.Sin(phase);
            }
            var clip = AudioClip.Create("Lab", samples.Length, 1, rate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private void Update()
        {
            var game = GameBootstrap.Instance;
            if (game == null) return;
            Rect area = Screen.safeArea;
            float scale = Mathf.Min(area.width / PixelCanvas.Width, area.height / PixelCanvas.Height);
            if (scale <= 0) return;
            if (scale >= 1) scale = Mathf.Floor(scale);
            _viewport = new Rect(Mathf.Round(area.center.x - 180 * scale),
                Mathf.Round(Screen.height - area.center.y - 320 * scale), 360 * scale, 640 * scale);

            float now = Time.unscaledTime;
            if (Input.touchCount > 0)
            {
                for (int i = 0; i < Mathf.Min(3, Input.touchCount); i++)
                {
                    Touch touch = Input.GetTouch(i);
                    if (touch.phase == TouchPhase.Began) Press(game, touch.position, now);
                }
            }
            else if (Input.GetMouseButtonDown(0))
            {
                Press(game, Input.mousePosition, now);
            }

            // The simulation still runs at the full update rate.
            if (now < _nextFrame) return;
            _nextFrame = now + 1f / 30;
            _screen.Draw(game.Simulation, game.PendingOfflineReport, now);
            _overlay.SetPixelData(_screen.Canvas.Pixels, 0);
            _overlay.Apply(false, false);
        }

        private void Press(GameBootstrap game, Vector2 position, float now)
        {
            float scale = _viewport.width / PixelCanvas.Width;
            int x = Mathf.FloorToInt((position.x - _viewport.x) / scale);
            int y = Mathf.FloorToInt((Screen.height - position.y - _viewport.y) / scale);
            var result = _screen.Press(game.Simulation, game.PendingOfflineReport.HasValue, x, y, now);
            _nextFrame = now;
            if (result == Feedback.None) return;
            if (result == Feedback.Collect) game.PendingOfflineReport = null;
            if (result == Feedback.Reset) game.ResetProgress();
            if (result == Feedback.Save || result == Feedback.Discovery) game.SaveNow();
            if (_screen.Sound)
            {
                _audio.PlayOneShot(result == Feedback.Tap ? _tap : result == Feedback.Discovery ? _discovery : _buy);
            }
#if UNITY_ANDROID || UNITY_IOS
            if (_screen.Haptics && Application.isMobilePlatform &&
                (result == Feedback.Buy || result == Feedback.Discovery))
            {
                Handheld.Vibrate();
            }
#endif
        }

        private void OnGUI()
        {
            if (Event.current.type != EventType.Repaint || _viewport.width <= 0) return;
            GUI.color = new Color(0.06f, 0.05f, 0.12f);
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = Color.white;
            float scale = _viewport.width / PixelCanvas.Width;
            GUI.DrawTexture(new Rect(_viewport.x, _viewport.y + 90 * scale, _viewport.width, 240 * scale), _room);
            GUI.DrawTexture(_viewport, _overlay);
        }

        private void OnDestroy()
        {
            Destroy(_overlay);
            Destroy(_tap);
            Destroy(_buy);
            Destroy(_discovery);
        }
    }
}
