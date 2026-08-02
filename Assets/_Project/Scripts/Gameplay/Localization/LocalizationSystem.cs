using System.Collections.Generic;
using UnityEngine;

namespace UnityEcosystem.Gameplay.Localization
{
    public enum Language
    {
        English,
        Spanish,
        French,
        German,
        Japanese
    }

    /// <summary>
    /// Global localization system that loads translation dictionaries dynamically.
    /// </summary>
    public static class LocalizationSystem
    {
        public static Language CurrentLanguage { get; set; } = Language.English;

        private static readonly Dictionary<string, string> _translations = new()
        {
            // Initial mock translations
            { "ui_play", "Play" },
            { "ui_settings", "Settings" },
            { "ui_quit", "Quit" },
            { "dialogue_welcome", "Welcome traveler!" }
        };

        public static string GetTranslation(string key)
        {
            if (_translations.TryGetValue(key, out var translation))
            {
                return translation;
            }
            return $"[{key}]";
        }

        public static void SetTranslation(string key, string value)
        {
            _translations[key] = value;
        }

        public static Dictionary<string, string> GetAllTranslations()
        {
            return _translations;
        }
    }
}
