
#nullable enable

namespace AI21
{
    /// <summary>
    ///
    /// </summary>
    public enum FileSearchToolResourceOutputLabelsFilterMode
    {
        /// <summary>
        ///
        /// </summary>
        And,
        /// <summary>
        ///
        /// </summary>
        Or,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class FileSearchToolResourceOutputLabelsFilterModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this FileSearchToolResourceOutputLabelsFilterMode value)
        {
            return value switch
            {
                FileSearchToolResourceOutputLabelsFilterMode.And => "AND",
                FileSearchToolResourceOutputLabelsFilterMode.Or => "OR",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static FileSearchToolResourceOutputLabelsFilterMode? ToEnum(string value)
        {
            return value switch
            {
                "AND" => FileSearchToolResourceOutputLabelsFilterMode.And,
                "OR" => FileSearchToolResourceOutputLabelsFilterMode.Or,
                _ => null,
            };
        }
    }
}