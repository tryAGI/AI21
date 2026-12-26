#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace AI21
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct MessagesItem : global::System.IEquatable<MessagesItem>
    {
        /// <summary>
        ///
        /// </summary>
        public global::AI21.ChatRequestMessageDiscriminatorRole? Role { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::AI21.UserMessage? User { get; init; }
#else
        public global::AI21.UserMessage? User { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(User))]
#endif
        public bool IsUser => User != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickUser(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::AI21.UserMessage? value)
        {
            value = User;
            return IsUser;
        }

        /// <summary>
        ///
        /// </summary>
        public global::AI21.UserMessage PickUser() => User is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'User' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::AI21.AssistantMessageInput? Assistant { get; init; }
#else
        public global::AI21.AssistantMessageInput? Assistant { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Assistant))]
#endif
        public bool IsAssistant => Assistant != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAssistant(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::AI21.AssistantMessageInput? value)
        {
            value = Assistant;
            return IsAssistant;
        }

        /// <summary>
        ///
        /// </summary>
        public global::AI21.AssistantMessageInput PickAssistant() => Assistant is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Assistant' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::AI21.ToolMessage? Tool { get; init; }
#else
        public global::AI21.ToolMessage? Tool { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Tool))]
#endif
        public bool IsTool => Tool != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickTool(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::AI21.ToolMessage? value)
        {
            value = Tool;
            return IsTool;
        }

        /// <summary>
        ///
        /// </summary>
        public global::AI21.ToolMessage PickTool() => Tool is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Tool' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::AI21.SystemMessage? System { get; init; }
#else
        public global::AI21.SystemMessage? System { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(System))]
#endif
        public bool IsSystem => System != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSystem(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::AI21.SystemMessage? value)
        {
            value = System;
            return IsSystem;
        }

        /// <summary>
        ///
        /// </summary>
        public global::AI21.SystemMessage PickSystem() => System is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'System' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator MessagesItem(global::AI21.UserMessage value) => new MessagesItem((global::AI21.UserMessage?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::AI21.UserMessage?(MessagesItem @this) => @this.User;

        /// <summary>
        ///
        /// </summary>
        public MessagesItem(global::AI21.UserMessage? value)
        {
            User = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static MessagesItem FromUser(global::AI21.UserMessage? value) => new MessagesItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator MessagesItem(global::AI21.AssistantMessageInput value) => new MessagesItem((global::AI21.AssistantMessageInput?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::AI21.AssistantMessageInput?(MessagesItem @this) => @this.Assistant;

        /// <summary>
        ///
        /// </summary>
        public MessagesItem(global::AI21.AssistantMessageInput? value)
        {
            Assistant = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static MessagesItem FromAssistant(global::AI21.AssistantMessageInput? value) => new MessagesItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator MessagesItem(global::AI21.ToolMessage value) => new MessagesItem((global::AI21.ToolMessage?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::AI21.ToolMessage?(MessagesItem @this) => @this.Tool;

        /// <summary>
        ///
        /// </summary>
        public MessagesItem(global::AI21.ToolMessage? value)
        {
            Tool = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static MessagesItem FromTool(global::AI21.ToolMessage? value) => new MessagesItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator MessagesItem(global::AI21.SystemMessage value) => new MessagesItem((global::AI21.SystemMessage?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::AI21.SystemMessage?(MessagesItem @this) => @this.System;

        /// <summary>
        ///
        /// </summary>
        public MessagesItem(global::AI21.SystemMessage? value)
        {
            System = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static MessagesItem FromSystem(global::AI21.SystemMessage? value) => new MessagesItem(value);

        /// <summary>
        ///
        /// </summary>
        public MessagesItem(
            global::AI21.ChatRequestMessageDiscriminatorRole? role,
            global::AI21.UserMessage? user,
            global::AI21.AssistantMessageInput? assistant,
            global::AI21.ToolMessage? tool,
            global::AI21.SystemMessage? system
            )
        {
            Role = role;

            User = user;
            Assistant = assistant;
            Tool = tool;
            System = system;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            System as object ??
            Tool as object ??
            Assistant as object ??
            User as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            User?.ToString() ??
            Assistant?.ToString() ??
            Tool?.ToString() ??
            System?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsUser && !IsAssistant && !IsTool && !IsSystem || !IsUser && IsAssistant && !IsTool && !IsSystem || !IsUser && !IsAssistant && IsTool && !IsSystem || !IsUser && !IsAssistant && !IsTool && IsSystem;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::AI21.UserMessage, TResult>? user = null,
            global::System.Func<global::AI21.AssistantMessageInput, TResult>? assistant = null,
            global::System.Func<global::AI21.ToolMessage, TResult>? tool = null,
            global::System.Func<global::AI21.SystemMessage, TResult>? system = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (User is { } __value0 && user != null)
            {
                return user(__value0);
            }
            else if (Assistant is { } __value1 && assistant != null)
            {
                return assistant(__value1);
            }
            else if (Tool is { } __value2 && tool != null)
            {
                return tool(__value2);
            }
            else if (System is { } __value3 && system != null)
            {
                return system(__value3);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::AI21.UserMessage>? user = null,

            global::System.Action<global::AI21.AssistantMessageInput>? assistant = null,

            global::System.Action<global::AI21.ToolMessage>? tool = null,

            global::System.Action<global::AI21.SystemMessage>? system = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (User is { } __value0)
            {
                user?.Invoke(__value0);
            }
            else if (Assistant is { } __value1)
            {
                assistant?.Invoke(__value1);
            }
            else if (Tool is { } __value2)
            {
                tool?.Invoke(__value2);
            }
            else if (System is { } __value3)
            {
                system?.Invoke(__value3);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::AI21.UserMessage>? user = null,
            global::System.Action<global::AI21.AssistantMessageInput>? assistant = null,
            global::System.Action<global::AI21.ToolMessage>? tool = null,
            global::System.Action<global::AI21.SystemMessage>? system = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (User is { } __value0)
            {
                user?.Invoke(__value0);
            }
            else if (Assistant is { } __value1)
            {
                assistant?.Invoke(__value1);
            }
            else if (Tool is { } __value2)
            {
                tool?.Invoke(__value2);
            }
            else if (System is { } __value3)
            {
                system?.Invoke(__value3);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                User,
                typeof(global::AI21.UserMessage),
                Assistant,
                typeof(global::AI21.AssistantMessageInput),
                Tool,
                typeof(global::AI21.ToolMessage),
                System,
                typeof(global::AI21.SystemMessage),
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
        public bool Equals(MessagesItem other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::AI21.UserMessage?>.Default.Equals(User, other.User) &&
                global::System.Collections.Generic.EqualityComparer<global::AI21.AssistantMessageInput?>.Default.Equals(Assistant, other.Assistant) &&
                global::System.Collections.Generic.EqualityComparer<global::AI21.ToolMessage?>.Default.Equals(Tool, other.Tool) &&
                global::System.Collections.Generic.EqualityComparer<global::AI21.SystemMessage?>.Default.Equals(System, other.System)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(MessagesItem obj1, MessagesItem obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<MessagesItem>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(MessagesItem obj1, MessagesItem obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is MessagesItem o && Equals(o);
        }
    }
}
