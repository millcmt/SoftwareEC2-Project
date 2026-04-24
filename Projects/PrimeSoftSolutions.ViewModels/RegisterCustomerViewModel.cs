using System.ComponentModel.DataAnnotations;

namespace PrimeSoftSolutions.ViewModels
{
    public class RegisterCustomerViewModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(60)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(60)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        [Compare("Password")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}