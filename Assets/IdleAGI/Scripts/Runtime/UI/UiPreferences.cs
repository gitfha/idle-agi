using IdleAGI.Core.Content;
using IdleAGI.Core.Simulation;
using UnityEngine;
using UnityEngine.Localization;
using IdleAGI.Core.Presentation;

namespace IdleAGI.Runtime.UI
{
    /// <summary>
    /// Display preferences. Stored in PlayerPrefs, not in the game save: they belong to the
    /// device, not the run, and must survive prestige and save resets.
    /// </summary>
    public sealed class UiPreferences
    {
        private const string ScientificKey = "ui.scientific";
        private const string BuyModeKey = "ui.buy_mode";
        private const string SoundKey = "ui.sound";
        private const string HapticsKey = "ui.haptics";
        private const string RivalModeKey = "dev.rival_mode";

        public string Language
        {
            get => PlayerPrefs.GetString("ui.language", "en");
            set
            {
                PlayerPrefs.SetString("ui.language", value);
                PlayerPrefs.Save();
            }
        }

        public GameText ResolveLanguage() =>
            GameText.Resolve(Language, new LocaleIdentifier(Application.systemLanguage).Code);

        public bool Scientific
        {
            get => PlayerPrefs.GetInt(ScientificKey, 0) == 1;
            set => PlayerPrefs.SetInt(ScientificKey, value ? 1 : 0);
        }

        public bool Sound
        {
            get => PlayerPrefs.GetInt(SoundKey, 1) == 1;
            set => PlayerPrefs.SetInt(SoundKey, value ? 1 : 0);
        }

        public bool Haptics
        {
            get => PlayerPrefs.GetInt(HapticsKey, 1) == 1;
            set => PlayerPrefs.SetInt(HapticsKey, value ? 1 : 0);
        }

        /// <summary>Playtest switch between the two rival versions (Design v2, section 8).</summary>
        public RivalMode RivalMode
        {
            get
            {
                int stored = PlayerPrefs.GetInt(RivalModeKey, (int)RivalMode.CatchUp);
                return System.Enum.IsDefined(typeof(RivalMode), stored) ? (RivalMode)stored : RivalMode.CatchUp;
            }

            set => PlayerPrefs.SetInt(RivalModeKey, (int)value);
        }

        public BuyMode BuyMode
        {
            get
            {
                int stored = PlayerPrefs.GetInt(BuyModeKey, (int)BuyMode.One);
                return System.Enum.IsDefined(typeof(BuyMode), stored) ? (BuyMode)stored : BuyMode.One;
            }

            set => PlayerPrefs.SetInt(BuyModeKey, (int)value);
        }
    }
}
