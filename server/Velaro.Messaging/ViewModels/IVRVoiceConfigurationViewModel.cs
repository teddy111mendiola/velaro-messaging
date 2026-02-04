using System;

namespace Velaro.Messaging.ViewModels
{
    public class IVRVoiceConfigurationViewModel
    {
        public int Id { get; set; }
        public int? SiteId { get; set; }
        public int? TeamId { get; set; }
        public string Name { get; set; }
        public string VoiceProvider { get; set; }
        public string VoiceId { get; set; }
        public string Model { get; set; }
        public double Speed { get; set; }
        public double Stability { get; set; }
        public double Similarity { get; set; }
        public string TranscriptionProvider { get; set; }
        public string TranscriptionLanguage { get; set; }
        public string SpeechModel { get; set; }
        public string VocabularyHints { get; set; }
        public string InterruptSensitivity { get; set; }
        public string Interruptible { get; set; }
        public bool? ReportInputDuringAgentSpeech { get; set; }
        public bool DtmfDetection { get; set; }
        public int? SpeechTimeout { get; set; }
        public int? SilenceDuration { get; set; }
        public int? MaxSpeechTime { get; set; }
        public double? EndOfSpeechTimeout { get; set; }
        public string Notes { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset? UpdatedAt { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
    }
}
