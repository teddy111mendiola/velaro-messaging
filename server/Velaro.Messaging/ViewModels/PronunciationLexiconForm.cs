using System.ComponentModel.DataAnnotations;

namespace Velaro.Messaging.ViewModels
{
    public class PronunciationLexiconForm
    {
        public int? TeamId { get; set; }

        [Required]
        [MaxLength(256)]
        public string CorrectedText { get; set; }

        [Required]
        [MaxLength(2048)]
        public string Misrecognitions { get; set; }

        [Required]
        public string Type { get; set; } = "Both";

        public bool IsActive { get; set; } = true;

        public int Order { get; set; }

        [MaxLength(512, ErrorMessage = "Notes cannot exceed 512 characters")]
        public string Notes { get; set; }
    }
}
