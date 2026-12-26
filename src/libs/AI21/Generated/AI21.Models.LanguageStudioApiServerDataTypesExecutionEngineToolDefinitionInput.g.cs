#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace AI21
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInput : global::System.IEquatable<LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInput>
    {
        /// <summary>
        ///
        /// </summary>
        public global::AI21.LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInputDiscriminatorType? Type { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::AI21.HTTPToolResourceInput? Http { get; init; }
#else
        public global::AI21.HTTPToolResourceInput? Http { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Http))]
#endif
        public bool IsHttp => Http != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickHttp(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::AI21.HTTPToolResourceInput? value)
        {
            value = Http;
            return IsHttp;
        }

        /// <summary>
        ///
        /// </summary>
        public global::AI21.HTTPToolResourceInput PickHttp() => Http is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Http' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::AI21.MCPToolResource? Mcp { get; init; }
#else
        public global::AI21.MCPToolResource? Mcp { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Mcp))]
#endif
        public bool IsMcp => Mcp != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickMcp(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::AI21.MCPToolResource? value)
        {
            value = Mcp;
            return IsMcp;
        }

        /// <summary>
        ///
        /// </summary>
        public global::AI21.MCPToolResource PickMcp() => Mcp is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Mcp' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::AI21.FileSearchToolResourceInput? FileSearch { get; init; }
#else
        public global::AI21.FileSearchToolResourceInput? FileSearch { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(FileSearch))]
#endif
        public bool IsFileSearch => FileSearch != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickFileSearch(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::AI21.FileSearchToolResourceInput? value)
        {
            value = FileSearch;
            return IsFileSearch;
        }

        /// <summary>
        ///
        /// </summary>
        public global::AI21.FileSearchToolResourceInput PickFileSearch() => FileSearch is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'FileSearch' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::AI21.WebSearchToolResource? WebSearch { get; init; }
#else
        public global::AI21.WebSearchToolResource? WebSearch { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(WebSearch))]
#endif
        public bool IsWebSearch => WebSearch != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickWebSearch(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::AI21.WebSearchToolResource? value)
        {
            value = WebSearch;
            return IsWebSearch;
        }

        /// <summary>
        ///
        /// </summary>
        public global::AI21.WebSearchToolResource PickWebSearch() => WebSearch is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'WebSearch' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInput(global::AI21.HTTPToolResourceInput value) => new LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInput((global::AI21.HTTPToolResourceInput?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::AI21.HTTPToolResourceInput?(LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInput @this) => @this.Http;

        /// <summary>
        ///
        /// </summary>
        public LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInput(global::AI21.HTTPToolResourceInput? value)
        {
            Http = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInput FromHttp(global::AI21.HTTPToolResourceInput? value) => new LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInput(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInput(global::AI21.MCPToolResource value) => new LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInput((global::AI21.MCPToolResource?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::AI21.MCPToolResource?(LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInput @this) => @this.Mcp;

        /// <summary>
        ///
        /// </summary>
        public LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInput(global::AI21.MCPToolResource? value)
        {
            Mcp = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInput FromMcp(global::AI21.MCPToolResource? value) => new LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInput(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInput(global::AI21.FileSearchToolResourceInput value) => new LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInput((global::AI21.FileSearchToolResourceInput?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::AI21.FileSearchToolResourceInput?(LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInput @this) => @this.FileSearch;

        /// <summary>
        ///
        /// </summary>
        public LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInput(global::AI21.FileSearchToolResourceInput? value)
        {
            FileSearch = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInput FromFileSearch(global::AI21.FileSearchToolResourceInput? value) => new LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInput(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInput(global::AI21.WebSearchToolResource value) => new LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInput((global::AI21.WebSearchToolResource?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::AI21.WebSearchToolResource?(LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInput @this) => @this.WebSearch;

        /// <summary>
        ///
        /// </summary>
        public LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInput(global::AI21.WebSearchToolResource? value)
        {
            WebSearch = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInput FromWebSearch(global::AI21.WebSearchToolResource? value) => new LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInput(value);

        /// <summary>
        ///
        /// </summary>
        public LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInput(
            global::AI21.LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInputDiscriminatorType? type,
            global::AI21.HTTPToolResourceInput? http,
            global::AI21.MCPToolResource? mcp,
            global::AI21.FileSearchToolResourceInput? fileSearch,
            global::AI21.WebSearchToolResource? webSearch
            )
        {
            Type = type;

            Http = http;
            Mcp = mcp;
            FileSearch = fileSearch;
            WebSearch = webSearch;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            WebSearch as object ??
            FileSearch as object ??
            Mcp as object ??
            Http as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Http?.ToString() ??
            Mcp?.ToString() ??
            FileSearch?.ToString() ??
            WebSearch?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsHttp && !IsMcp && !IsFileSearch && !IsWebSearch || !IsHttp && IsMcp && !IsFileSearch && !IsWebSearch || !IsHttp && !IsMcp && IsFileSearch && !IsWebSearch || !IsHttp && !IsMcp && !IsFileSearch && IsWebSearch;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::AI21.HTTPToolResourceInput, TResult>? http = null,
            global::System.Func<global::AI21.MCPToolResource, TResult>? mcp = null,
            global::System.Func<global::AI21.FileSearchToolResourceInput, TResult>? fileSearch = null,
            global::System.Func<global::AI21.WebSearchToolResource, TResult>? webSearch = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Http is { } __value0 && http != null)
            {
                return http(__value0);
            }
            else if (Mcp is { } __value1 && mcp != null)
            {
                return mcp(__value1);
            }
            else if (FileSearch is { } __value2 && fileSearch != null)
            {
                return fileSearch(__value2);
            }
            else if (WebSearch is { } __value3 && webSearch != null)
            {
                return webSearch(__value3);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::AI21.HTTPToolResourceInput>? http = null,

            global::System.Action<global::AI21.MCPToolResource>? mcp = null,

            global::System.Action<global::AI21.FileSearchToolResourceInput>? fileSearch = null,

            global::System.Action<global::AI21.WebSearchToolResource>? webSearch = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Http is { } __value0)
            {
                http?.Invoke(__value0);
            }
            else if (Mcp is { } __value1)
            {
                mcp?.Invoke(__value1);
            }
            else if (FileSearch is { } __value2)
            {
                fileSearch?.Invoke(__value2);
            }
            else if (WebSearch is { } __value3)
            {
                webSearch?.Invoke(__value3);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::AI21.HTTPToolResourceInput>? http = null,
            global::System.Action<global::AI21.MCPToolResource>? mcp = null,
            global::System.Action<global::AI21.FileSearchToolResourceInput>? fileSearch = null,
            global::System.Action<global::AI21.WebSearchToolResource>? webSearch = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Http is { } __value0)
            {
                http?.Invoke(__value0);
            }
            else if (Mcp is { } __value1)
            {
                mcp?.Invoke(__value1);
            }
            else if (FileSearch is { } __value2)
            {
                fileSearch?.Invoke(__value2);
            }
            else if (WebSearch is { } __value3)
            {
                webSearch?.Invoke(__value3);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Http,
                typeof(global::AI21.HTTPToolResourceInput),
                Mcp,
                typeof(global::AI21.MCPToolResource),
                FileSearch,
                typeof(global::AI21.FileSearchToolResourceInput),
                WebSearch,
                typeof(global::AI21.WebSearchToolResource),
            };
            const int offset = unchecked((int)2166136261);
            const int prime = 16777619;
            static int HashCodeAggregator(int hashCode, object? value) => value == null
                ? (hashCode ^ 0) * prime
                : (hashCode ^ value.GetHashCode()) * prime;

            return global::System.Linq.Enumerable.Aggregate(fields, offset, HashCodeAggregator);
        }

        /// <summary>
        ///
        /// </summary>
        public bool Equals(LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInput other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::AI21.HTTPToolResourceInput?>.Default.Equals(Http, other.Http) &&
                global::System.Collections.Generic.EqualityComparer<global::AI21.MCPToolResource?>.Default.Equals(Mcp, other.Mcp) &&
                global::System.Collections.Generic.EqualityComparer<global::AI21.FileSearchToolResourceInput?>.Default.Equals(FileSearch, other.FileSearch) &&
                global::System.Collections.Generic.EqualityComparer<global::AI21.WebSearchToolResource?>.Default.Equals(WebSearch, other.WebSearch)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInput obj1, LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInput obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInput>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInput obj1, LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInput obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is LanguageStudioApiServerDataTypesExecutionEngineToolDefinitionInput o && Equals(o);
        }
    }
}
