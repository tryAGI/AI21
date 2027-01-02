
#nullable enable

namespace AI21
{
    /// <summary>
    ///
    /// </summary>
    public enum ToolDefinitionOutputDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        FileSearch,
        /// <summary>
        ///
        /// </summary>
        Http,
        /// <summary>
        ///
        /// </summary>
        Mcp,
        /// <summary>
        ///
        /// </summary>
        WebSearch,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ToolDefinitionOutputDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ToolDefinitionOutputDiscriminatorType value)
        {
            return value switch
            {
                ToolDefinitionOutputDiscriminatorType.FileSearch => "file_search",
                ToolDefinitionOutputDiscriminatorType.Http => "http",
                ToolDefinitionOutputDiscriminatorType.Mcp => "mcp",
                ToolDefinitionOutputDiscriminatorType.WebSearch => "web_search",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ToolDefinitionOutputDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "file_search" => ToolDefinitionOutputDiscriminatorType.FileSearch,
                "http" => ToolDefinitionOutputDiscriminatorType.Http,
                "mcp" => ToolDefinitionOutputDiscriminatorType.Mcp,
                "web_search" => ToolDefinitionOutputDiscriminatorType.WebSearch,
                _ => null,
            };
        }
    }
}