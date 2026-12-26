
#nullable enable

namespace AI21
{
    /// <summary>
    ///
    /// </summary>
    public enum FileSearchToolResourceInputResponseLanguage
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
    public static class FileSearchToolResourceInputResponseLanguageExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this FileSearchToolResourceInputResponseLanguage value)
        {
            return value switch
            {
                FileSearchToolResourceInputResponseLanguage.Arabic => "arabic",
                FileSearchToolResourceInputResponseLanguage.Dutch => "dutch",
                FileSearchToolResourceInputResponseLanguage.English => "english",
                FileSearchToolResourceInputResponseLanguage.French => "french",
                FileSearchToolResourceInputResponseLanguage.German => "german",
                FileSearchToolResourceInputResponseLanguage.Hebrew => "hebrew",
                FileSearchToolResourceInputResponseLanguage.Italian => "italian",
                FileSearchToolResourceInputResponseLanguage.Portuguese => "portuguese",
                FileSearchToolResourceInputResponseLanguage.Spanish => "spanish",
                FileSearchToolResourceInputResponseLanguage.Unset => "unset",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static FileSearchToolResourceInputResponseLanguage? ToEnum(string value)
        {
            return value switch
            {
                "arabic" => FileSearchToolResourceInputResponseLanguage.Arabic,
                "dutch" => FileSearchToolResourceInputResponseLanguage.Dutch,
                "english" => FileSearchToolResourceInputResponseLanguage.English,
                "french" => FileSearchToolResourceInputResponseLanguage.French,
                "german" => FileSearchToolResourceInputResponseLanguage.German,
                "hebrew" => FileSearchToolResourceInputResponseLanguage.Hebrew,
                "italian" => FileSearchToolResourceInputResponseLanguage.Italian,
                "portuguese" => FileSearchToolResourceInputResponseLanguage.Portuguese,
                "spanish" => FileSearchToolResourceInputResponseLanguage.Spanish,
                "unset" => FileSearchToolResourceInputResponseLanguage.Unset,
                _ => null,
            };
        }
    }
}