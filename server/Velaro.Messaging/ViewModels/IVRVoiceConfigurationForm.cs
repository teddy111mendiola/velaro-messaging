using System.ComponentModel.DataAnnotations;

namespace Velaro.Messaging.ViewModels
{
    public class IVRVoiceConfigurationForm
    {
        public int? TeamId { get; set; }

        [Required]
        [MaxLength(256)]
        public string Name { get; set; }

        [MaxLength(50)]
        public string VoiceProvider { get; set; } = "ElevenLabs";

        [MaxLength(256)]
        public string VoiceId { get; set; }

        [MaxLength(100)]
        public string Model { get; set; }

        public double Speed { get; set; } = 1.0;

        public double Stability { get; set; } = 1.0;

        public double Similarity { get; set; } = 1.0;

        [MaxLength(50)]
        public string TranscriptionProvider { get; set; } = "Deepgram";

        [MaxLength(20)]
        public string TranscriptionLanguage { get; set; } = "en-US";

        [MaxLength(100)]
        public string SpeechModel { get; set; }

        [MaxLength(2048)]
        public string VocabularyHints { get; set; }

        [MaxLength(20)]
        public string InterruptSensitivity { get; set; } = "low";

        [MaxLength(20)]
        public string Interruptible { get; set; } = "speech";

        public bool? ReportInputDuringAgentSpeech { get; set; }

        public bool DtmfDetection { get; set; } = true;

        public int? SpeechTimeout { get; set; } = 5;

        public int? SilenceDuration { get; set; } = 1000;

        public int? MaxSpeechTime { get; set; } = 60;

        public double? EndOfSpeechTimeout { get; set; } = 1.5;

        [MaxLength(512, ErrorMessage = "Notes cannot exceed 512 characters")]
        public string Notes { get; set; }
    }
}
