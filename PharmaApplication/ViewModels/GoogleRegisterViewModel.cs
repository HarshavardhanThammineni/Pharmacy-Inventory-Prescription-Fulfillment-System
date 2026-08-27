using System.ComponentModel.DataAnnotations;

namespace PharmaApplication.ViewModels
{
    public class GoogleRegisterViewModel
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a role.")]
        public string RoleName { get; set; } = string.Empty;
    }
}