#nullable enable

namespace AI21.JsonConverters
{
    /// <inheritdoc />
    public sealed class LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInputDiscriminatorTypeJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::AI21.LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInputDiscriminatorType>
    {
        /// <inheritdoc />
        public override global::AI21.LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInputDiscriminatorType Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            switch (reader.TokenType)
            {
                case global::System.Text.Json.JsonTokenType.String:
                {
                    var stringValue = reader.GetString();
                    if (stringValue != null)
                    {
                        return global::AI21.LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInputDiscriminatorTypeExtensions.ToEnum(stringValue) ?? throw new global::System.Text.Json.JsonException($"Unknown value '{stringValue}' for global::AI21.LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInputDiscriminatorType.");
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::AI21.LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInputDiscriminatorType)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::AI21.LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInputDiscriminatorType);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::AI21.LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInputDiscriminatorType value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            writer.WriteStringValue(global::AI21.LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInputDiscriminatorTypeExtensions.ToValueString(value));
        }
    }
}
