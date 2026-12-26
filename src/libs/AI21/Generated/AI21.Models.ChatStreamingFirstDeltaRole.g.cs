
#nullable enable

namespace AI21
{
    /// <summary>
    ///
    /// </summary>
    public enum ChatStreamingFirstDeltaRole
    {
        /// <summary>
        ///
        /// </summary>
        Assistant,
        /// <summary>
        ///
        /// </summary>
        System,
        /// <summary>
        ///
        /// </summary>
        Tool,
        /// <summary>
        ///
        /// </summary>
        User,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ChatStreamingFirstDeltaRoleExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ChatStreamingFirstDeltaRole value)
        {
            return value switch
            {
                ChatStreamingFirstDeltaRole.Assistant => "assistant",
                ChatStreamingFirstDeltaRole.System => "system",
                ChatStreamingFirstDeltaRole.Tool => "tool",
                ChatStreamingFirstDeltaRole.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ChatStreamingFirstDeltaRole? ToEnum(string value)
        {
            return value switch
            {
                "assistant" => ChatStreamingFirstDeltaRole.Assistant,
                "system" => ChatStreamingFirstDeltaRole.System,
                "tool" => ChatStreamingFirstDeltaRole.Tool,
                "user" => ChatStreamingFirstDeltaRole.User,
                _ => null,
            };
        }
    }
}