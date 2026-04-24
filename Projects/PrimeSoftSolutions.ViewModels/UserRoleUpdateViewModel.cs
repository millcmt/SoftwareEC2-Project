using System.ComponentModel.DataAnnotations;

namespace PrimeSoftSolutions.ViewModels
{
    public class UserRoleUpdateViewModel
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        [Required]
        public string Role { get; set; } = "Customer";
    }
}