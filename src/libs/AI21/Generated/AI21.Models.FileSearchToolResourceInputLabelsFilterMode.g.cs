
#nullable enable

namespace AI21
{
    /// <summary>
    ///
    /// </summary>
    public enum FileSearchToolResourceInputLabelsFilterMode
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
    public static class FileSearchToolResourceInputLabelsFilterModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this FileSearchToolResourceInputLabelsFilterMode value)
        {
            return value switch
            {
                FileSearchToolResourceInputLabelsFilterMode.And => "AND",
                FileSearchToolResourceInputLabelsFilterMode.Or => "OR",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static FileSearchToolResourceInputLabelsFilterMode? ToEnum(string value)
        {
            return value switch
            {
                "AND" => FileSearchToolResourceInputLabelsFilterMode.And,
                "OR" => FileSearchToolResourceInputLabelsFilterMode.Or,
                _ => null,
            };
        }
    }
}