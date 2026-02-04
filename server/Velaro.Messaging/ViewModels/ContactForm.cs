using System.ComponentModel.DataAnnotations;

namespace Velaro.Messaging.ViewModels
{
    public class ContactForm
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; }

        [MaxLength(200)]
        public string Email { get; set; }
    }
}