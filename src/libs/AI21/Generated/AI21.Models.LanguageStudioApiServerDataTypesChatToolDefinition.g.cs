
#nullable enable

namespace AI21
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class LanguageStudioApiServerDataTypesChatToolDefinition
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"function"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "function";

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("function")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::AI21.FunctionToolDefinition Function { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="LanguageStudioApiServerDataTypesChatToolDefinition" /> class.
        /// </summary>
        /// <param name="function"></param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public LanguageStudioApiServerDataTypesChatToolDefinition(
            global::AI21.FunctionToolDefinition function,
            string type = "function")
        {
            this.Type = type;
            this.Function = function ?? throw new global::System.ArgumentNullException(nameof(function));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="LanguageStudioApiServerDataTypesChatToolDefinition" /> class.
        /// </summary>
        public LanguageStudioApiServerDataTypesChatToolDefinition()
        {
        }

        /// <summary>
        /// Creates a new <see cref="LanguageStudioApiServerDataTypesChatToolDefinition"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static LanguageStudioApiServerDataTypesChatToolDefinition FromFunction(global::AI21.FunctionToolDefinition function)
        {
            return new LanguageStudioApiServerDataTypesChatToolDefinition
            {
                Function = function,
            };
        }

    }
}