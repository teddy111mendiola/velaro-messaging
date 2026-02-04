namespace Velaro.Messaging.Constants
{
    /// <summary>
    /// Defines IVR error categories for caller-facing error messages
    /// </summary>
    public static class IVRErrorCategory
    {
        /// <summary>
        /// No workflow or automation configured for this integration
        /// Scenario: Configuration error - no workflow assigned
        /// </summary>
        public const string NO_WORKFLOW = "NO_WORKFLOW";

        /// <summary>
        /// No agents available to handle the call
        /// Scenario: All agents busy or offline
        /// </summary>
        public const string NO_AGENTS_AVAILABLE = "NO_AGENTS_AVAILABLE";

        /// <summary>
        /// System error during call processing
        /// Scenario: Unexpected exceptions, database errors, service failures
        /// </summary>
        public const string SYSTEM_ERROR = "SYSTEM_ERROR";

        /// <summary>
        /// User did not provide input within timeout period
        /// Scenario: Silence timeout, no speech detected
        /// </summary>
        public const string INPUT_TIMEOUT = "INPUT_TIMEOUT";

        /// <summary>
        /// User provided invalid or unrecognized input
        /// Scenario: Speech not understood, invalid option selected
        /// </summary>
        public const string INVALID_INPUT = "INVALID_INPUT";

        /// <summary>
        /// Workflow execution error
        /// Scenario: Workflow logic error, HTTP request failure, etc.
        /// </summary>
        public const string WORKFLOW_ERROR = "WORKFLOW_ERROR";

        /// <summary>
        /// AI service error
        /// Scenario: AI API failure, timeout, or processing error
        /// </summary>
        public const string AI_ERROR = "AI_ERROR";

        /// <summary>
        /// Transcription service error
        /// Scenario: Speech-to-text service failure
        /// </summary>
        public const string TRANSCRIPTION_ERROR = "TRANSCRIPTION_ERROR";

        /// <summary>
        /// TTS service error
        /// Scenario: Text-to-speech service failure
        /// </summary>
        public const string TTS_ERROR = "TTS_ERROR";

        /// <summary>
        /// WebSocket connection error
        /// Scenario: Connection issues between Twilio and server
        /// </summary>
        public const string CONNECTION_ERROR = "CONNECTION_ERROR";

        /// <summary>
        /// Maximum retry attempts exceeded
        /// Scenario: User failed to provide valid input after multiple attempts
        /// </summary>
        public const string MAX_RETRIES_EXCEEDED = "MAX_RETRIES_EXCEEDED";
    }
}
