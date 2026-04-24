using System.ComponentModel.DataAnnotations;

namespace PrimeSoftSolutions.Models
{
    public class UserAccount
    {
        public int Id { get; set; }

        [Required]
        [StringLength(60)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(60)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string PasswordHash { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Role { get; set; } = "Customer";

        public bool IsActive { get; set; } = true;

        public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
    }
}