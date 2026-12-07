using UnityEngine;

namespace Noel.Core
{
    public enum Language
    {
        Turkish,
        English
    }

    /// <summary>The language every text and number is shown in. Chosen in the settings; a new player gets the system's.</summary>
    public static class Localization
    {
        public static Language Current { get; set; } = Language.Turkish;

        public static Language FromSystem() =>
            Application.systemLanguage == SystemLanguage.Turkish ? Language.Turkish : Language.English;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void UseSavedLanguage() => Current = GameSettings.Load().Language;
    }
}
