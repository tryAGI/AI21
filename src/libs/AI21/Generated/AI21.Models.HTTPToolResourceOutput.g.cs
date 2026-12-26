
#nullable enable

namespace AI21
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class HTTPToolResourceOutput
    {
        /// <summary>
        /// Default Value: http
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string? Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("function")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::AI21.HTTPToolFunctionOutput Function { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("endpoint")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::AI21.HTTPToolEndpoint Endpoint { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="HTTPToolResourceOutput" /> class.
        /// </summary>
        /// <param name="function"></param>
        /// <param name="endpoint"></param>
        /// <param name="type">
        /// Default Value: http
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public HTTPToolResourceOutput(
            global::AI21.HTTPToolFunctionOutput function,
            global::AI21.HTTPToolEndpoint endpoint,
            string? type)
        {
            this.Type = type;
            this.Function = function ?? throw new global::System.ArgumentNullException(nameof(function));
            this.Endpoint = endpoint ?? throw new global::System.ArgumentNullException(nameof(endpoint));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="HTTPToolResourceOutput" /> class.
        /// </summary>
        public HTTPToolResourceOutput()
        {
        }

    }
}