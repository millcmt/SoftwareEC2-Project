
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace BnsBankingApp.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [StringLength(120)]
        public string FullName { get; set; } = string.Empty;

        [StringLength(200)]
        public string? AddressLine { get; set; }

        public bool MustChangePassword { get; set; } = true;

        public bool IsActive { get; set; } = true;
    }
}