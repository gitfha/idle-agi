using UnityEngine;

namespace IdleAGI.Runtime.Feedback
{
    public enum HapticStrength
    {
        /// <summary>Light tick per tap.</summary>
        Light,

        /// <summary>Purchases.</summary>
        Medium,

        /// <summary>Breakthroughs and new eras (GDD: "medium thump").</summary>
        Heavy,
    }

    /// <summary>
    /// Short vibrations (GDD: Haptics). Android uses VibrationEffect for short, soft pulses.
    /// iOS needs a small native plugin (UIImpactFeedbackGenerator); until then it is a no-op there,
    /// as it is in the editor.
    /// </summary>
    public sealed class Haptics
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        private readonly AndroidJavaObject _vibrator;
        private readonly int _sdkLevel;
#endif

#if UNITY_ANDROID
        // Never true. Referencing Handheld.Vibrate makes Unity add the VIBRATE permission on Android.
        private static readonly bool ForceVibratePermission = false;
#endif

        public Haptics()
        {
#if UNITY_ANDROID
            if (ForceVibratePermission)
            {
                Handheld.Vibrate();
            }
#endif

#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
                using (var version = new AndroidJavaClass("android.os.Build$VERSION"))
                {
                    _vibrator = activity.Call<AndroidJavaObject>("getSystemService", "vibrator");
                    _sdkLevel = version.GetStatic<int>("SDK_INT");
                }
            }
            catch (System.Exception exception)
            {
                Debug.LogWarning("Haptics unavailable: " + exception.Message);
            }
#endif
        }

        public bool Enabled { get; set; } = true;

        public void Play(HapticStrength strength)
        {
            if (!Enabled)
            {
                return;
            }

#if UNITY_ANDROID && !UNITY_EDITOR
            if (_vibrator == null)
            {
                return;
            }

            long milliseconds;
            int amplitude;
            switch (strength)
            {
                case HapticStrength.Light:
                    milliseconds = 8;
                    amplitude = 40;
                    break;
                case HapticStrength.Medium:
                    milliseconds = 18;
                    amplitude = 120;
                    break;
                default:
                    milliseconds = 40;
                    amplitude = 255;
                    break;
            }

            try
            {
                if (_sdkLevel >= 26)
                {
                    using (var effectClass = new AndroidJavaClass("android.os.VibrationEffect"))
                    using (AndroidJavaObject effect = effectClass.CallStatic<AndroidJavaObject>("createOneShot", milliseconds, amplitude))
                    {
                        _vibrator.Call("vibrate", effect);
                    }
                }
                else
                {
                    _vibrator.Call("vibrate", milliseconds);
                }
            }
            catch (System.Exception exception)
            {
                Debug.LogWarning("Haptics failed: " + exception.Message);
                _vibrator.Dispose();
                Enabled = false;
            }
#endif
        }
    }
}
