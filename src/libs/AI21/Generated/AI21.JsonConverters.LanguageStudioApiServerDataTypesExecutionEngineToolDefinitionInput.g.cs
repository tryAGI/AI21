#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace AI21.JsonConverters
{
    /// <inheritdoc />
    public class LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInputJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::AI21.LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInput>
    {
        /// <inheritdoc />
        public override global::AI21.LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInput Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::AI21.LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInputDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::AI21.LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInputDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::AI21.LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInputDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::AI21.HTTPToolResourceInput? http = default;
            if (discriminator?.Type == global::AI21.LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInputDiscriminatorType.Http)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::AI21.HTTPToolResourceInput), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::AI21.HTTPToolResourceInput> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::AI21.HTTPToolResourceInput)}");
                http = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::AI21.MCPToolResource? mcp = default;
            if (discriminator?.Type == global::AI21.LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInputDiscriminatorType.Mcp)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::AI21.MCPToolResource), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::AI21.MCPToolResource> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::AI21.MCPToolResource)}");
                mcp = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::AI21.FileSearchToolResourceInput? fileSearch = default;
            if (discriminator?.Type == global::AI21.LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInputDiscriminatorType.FileSearch)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::AI21.FileSearchToolResourceInput), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::AI21.FileSearchToolResourceInput> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::AI21.FileSearchToolResourceInput)}");
                fileSearch = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::AI21.WebSearchToolResource? webSearch = default;
            if (discriminator?.Type == global::AI21.LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInputDiscriminatorType.WebSearch)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::AI21.WebSearchToolResource), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::AI21.WebSearchToolResource> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::AI21.WebSearchToolResource)}");
                webSearch = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::AI21.LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInput(
                discriminator?.Type,
                http,

                mcp,

                fileSearch,

                webSearch
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::AI21.LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInput value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsHttp)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::AI21.HTTPToolResourceInput), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::AI21.HTTPToolResourceInput?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::AI21.HTTPToolResourceInput).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickHttp(), typeInfo);
            }
            else if (value.IsMcp)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::AI21.MCPToolResource), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::AI21.MCPToolResource?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::AI21.MCPToolResource).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickMcp(), typeInfo);
            }
            else if (value.IsFileSearch)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::AI21.FileSearchToolResourceInput), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::AI21.FileSearchToolResourceInput?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::AI21.FileSearchToolResourceInput).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickFileSearch(), typeInfo);
            }
            else if (value.IsWebSearch)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::AI21.WebSearchToolResource), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::AI21.WebSearchToolResource?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::AI21.WebSearchToolResource).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickWebSearch(), typeInfo);
            }
        }
    }
}