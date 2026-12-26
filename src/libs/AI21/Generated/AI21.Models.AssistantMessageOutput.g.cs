
#nullable enable

namespace AI21
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AssistantMessageOutput
    {
        /// <summary>
        /// Default Value: assistant
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("role")]
        public string? Role { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("content")]
        public string? Content { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tool_calls")]
        public global::System.Collections.Generic.IList<global::AI21.ToolCall>? ToolCalls { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reasoning_content")]
        public string? ReasoningContent { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AssistantMessageOutput" /> class.
        /// </summary>
        /// <param name="role">
        /// Default Value: assistant
        /// </param>
        /// <param name="content"></param>
        /// <param name="toolCalls"></param>
        /// <param name="reasoningContent"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AssistantMessageOutput(
            string? role,
            string? content,
            global::System.Collections.Generic.IList<global::AI21.ToolCall>? toolCalls,
            string? reasoningContent)
        {
            this.Role = role;
            this.Content = content;
            this.ToolCalls = toolCalls;
            this.ReasoningContent = reasoningContent;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AssistantMessageOutput" /> class.
        /// </summary>
        public AssistantMessageOutput()
        {
        }

    }
}