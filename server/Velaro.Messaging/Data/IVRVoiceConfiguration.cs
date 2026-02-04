using System;

namespace Velaro.Messaging.Data
{
    public class IVRVoiceConfiguration
    {
        public int Id { get; set; }
        public int SiteId { get; set; }
        public int? TeamId { get; set; }
        public virtual Team Team { get; set; }

        /// <summary>
        /// Configuration name for easy identification
        /// </summary>
        public string Name { get; set; }

        // Text-to-Speech (TTS) Configuration
        /// <summary>
        /// Voice provider: "ElevenLabs", "Polly", etc.
        /// </summary>
        public string VoiceProvider { get; set; } = "ElevenLabs";

        /// <summary>
        /// Provider-specific voice ID (e.g., ElevenLabs voice ID)
        /// </summary>
        public string VoiceId { get; set; }

        /// <summary>
        /// Model/version identifier (e.g., "turbo_v2_5" for ElevenLabs)
        /// </summary>
        public string Model { get; set; }

        /// <summary>
        /// Speech speed (default: 1.0)
        /// </summary>
        public double Speed { get; set; } = 1.0;

        /// <summary>
        /// Voice stability (default: 1.0)
        /// </summary>
        public double Stability { get; set; } = 1.0;

        /// <summary>
        /// Voice similarity/consistency (default: 1.0)
        /// </summary>
        public double Similarity { get; set; } = 1.0;

        // Speech-to-Text (STT) Configuration
        /// <summary>
        /// Transcription provider: "Deepgram", "AssemblyAI", etc.
        /// </summary>
        public string TranscriptionProvider { get; set; } = "Deepgram";

        /// <summary>
        /// Language code (e.g., "en-US")
        /// </summary>
        public string TranscriptionLanguage { get; set; } = "en-US";

        /// <summary>
        /// Speech-to-text model identifier (e.g., "nova-3-general")
        /// </summary>
        public string SpeechModel { get; set; }

        /// <summary>
        /// Comma-separated vocabulary hints for better recognition
        /// </summary>
        public string VocabularyHints { get; set; }

        // Conversation Relay Configuration
        /// <summary>
        /// Interrupt sensitivity: "low", "medium", "high"
        /// </summary>
        public string InterruptSensitivity { get; set; } = "low";

        /// <summary>
        /// Interruptible mode: "speech", "dtmf", "both"
        /// </summary>
        public string Interruptible { get; set; } = "speech";

        /// <summary>
        /// Whether to report input during agent speech
        /// </summary>
        public bool? ReportInputDuringAgentSpeech { get; set; }

        /// <summary>
        /// Enable DTMF detection
        /// </summary>
        public bool DtmfDetection { get; set; } = true;

        // Speech and Silence Detection Configuration (Twilio Gather Settings)
        /// <summary>
        /// Initial silence timeout in seconds - how long to wait before assuming user won't speak (default: 5s)
        /// </summary>
        public int? SpeechTimeout { get; set; } = 5;

        /// <summary>
        /// Silence duration in milliseconds - how long of silence to consider speech complete (default: 1000ms = 1s)
        /// Increase for slow speakers to avoid cutting them off mid-thought
        /// </summary>
        public int? SilenceDuration { get; set; } = 1000;

        /// <summary>
        /// Maximum speech time in seconds - total time allowed to listen for speech (default: 60s)
        /// </summary>
        public int? MaxSpeechTime { get; set; } = 60;

        /// <summary>
        /// End-of-speech timeout in seconds - how long to wait after speech ends before processing (default: 1.5s)
        /// Useful for slow speakers who pause between thoughts
        /// </summary>
        public double? EndOfSpeechTimeout { get; set; } = 1.5;

        // Audit fields
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset? UpdatedAt { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
    }
}
