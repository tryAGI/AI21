
#nullable enable

namespace AI21
{
    /// <summary>
    ///
    /// </summary>
    public enum FileSearchToolResourceOutputResponseLanguage
    {
        /// <summary>
        ///
        /// </summary>
        Arabic,
        /// <summary>
        ///
        /// </summary>
        Dutch,
        /// <summary>
        ///
        /// </summary>
        English,
        /// <summary>
        ///
        /// </summary>
        French,
        /// <summary>
        ///
        /// </summary>
        German,
        /// <summary>
        ///
        /// </summary>
        Hebrew,
        /// <summary>
        ///
        /// </summary>
        Italian,
        /// <summary>
        ///
        /// </summary>
        Portuguese,
        /// <summary>
        ///
        /// </summary>
        Spanish,
        /// <summary>
        ///
        /// </summary>
        Unset,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class FileSearchToolResourceOutputResponseLanguageExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this FileSearchToolResourceOutputResponseLanguage value)
        {
            return value switch
            {
                FileSearchToolResourceOutputResponseLanguage.Arabic => "arabic",
                FileSearchToolResourceOutputResponseLanguage.Dutch => "dutch",
                FileSearchToolResourceOutputResponseLanguage.English => "english",
                FileSearchToolResourceOutputResponseLanguage.French => "french",
                FileSearchToolResourceOutputResponseLanguage.German => "german",
                FileSearchToolResourceOutputResponseLanguage.Hebrew => "hebrew",
                FileSearchToolResourceOutputResponseLanguage.Italian => "italian",
                FileSearchToolResourceOutputResponseLanguage.Portuguese => "portuguese",
                FileSearchToolResourceOutputResponseLanguage.Spanish => "spanish",
                FileSearchToolResourceOutputResponseLanguage.Unset => "unset",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static FileSearchToolResourceOutputResponseLanguage? ToEnum(string value)
        {
            return value switch
            {
                "arabic" => FileSearchToolResourceOutputResponseLanguage.Arabic,
                "dutch" => FileSearchToolResourceOutputResponseLanguage.Dutch,
                "english" => FileSearchToolResourceOutputResponseLanguage.English,
                "french" => FileSearchToolResourceOutputResponseLanguage.French,
                "german" => FileSearchToolResourceOutputResponseLanguage.German,
                "hebrew" => FileSearchToolResourceOutputResponseLanguage.Hebrew,
                "italian" => FileSearchToolResourceOutputResponseLanguage.Italian,
                "portuguese" => FileSearchToolResourceOutputResponseLanguage.Portuguese,
                "spanish" => FileSearchToolResourceOutputResponseLanguage.Spanish,
                "unset" => FileSearchToolResourceOutputResponseLanguage.Unset,
                _ => null,
            };
        }
    }
}