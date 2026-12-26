
#nullable enable

namespace AI21
{
    /// <summary>
    ///
    /// </summary>
    public enum LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInputDiscriminatorType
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
    public static class LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInputDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInputDiscriminatorType value)
        {
            return value switch
            {
                LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInputDiscriminatorType.FileSearch => "file_search",
                LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInputDiscriminatorType.Http => "http",
                LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInputDiscriminatorType.Mcp => "mcp",
                LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInputDiscriminatorType.WebSearch => "web_search",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInputDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "file_search" => LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInputDiscriminatorType.FileSearch,
                "http" => LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInputDiscriminatorType.Http,
                "mcp" => LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInputDiscriminatorType.Mcp,
                "web_search" => LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInputDiscriminatorType.WebSearch,
                _ => null,
            };
        }
    }
}