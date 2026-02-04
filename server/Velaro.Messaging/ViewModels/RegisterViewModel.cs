using System.ComponentModel.DataAnnotations;

namespace Velaro.Messaging.ViewModels
{
    public class RegisterViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [StringLength(100)]
        public string CompanyName { get; set; }
    }
}
