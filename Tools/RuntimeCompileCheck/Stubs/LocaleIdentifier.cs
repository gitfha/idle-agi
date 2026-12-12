// Unity Localization is distributed via UPM, outside the UnityEngine.Modules reference assembly.
namespace UnityEngine.Localization
{
    public readonly struct LocaleIdentifier
    {
        public LocaleIdentifier(SystemLanguage language) => Code = language == SystemLanguage.German ? "de" : "en";
        public string Code { get; }
    }
}
