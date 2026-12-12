
#nullable enable

namespace V0
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ChatsResolveTaskResponseError
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"service_unavailable"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("code")]
        public string Code { get; set; } = "service_unavailable";

        /// <summary>
        ///
        /// </summary>
        /// <default>"service_unavailable"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "service_unavailable";

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Message { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ChatsResolveTaskResponseError" /> class.
        /// </summary>
        /// <param name="message"></param>
        /// <param name="code"></param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ChatsResolveTaskResponseError(
            string message,
            string code = "service_unavailable",
            string type = "service_unavailable")
        {
            this.Code = code;
            this.Type = type;
            this.Message = message ?? throw new global::System.ArgumentNullException(nameof(message));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ChatsResolveTaskResponseError" /> class.
        /// </summary>
        public ChatsResolveTaskResponseError()
        {
        }

        /// <summary>
        /// Creates a new <see cref="ChatsResolveTaskResponseError"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static ChatsResolveTaskResponseError FromMessage(string message)
        {
            return new ChatsResolveTaskResponseError
            {
                Message = message,
            };
        }

    }
}