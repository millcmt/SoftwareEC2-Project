using System.ComponentModel.DataAnnotations;

namespace BnsBankingApp.Models
{
    public class BankCard
    {
        public int Id { get; set; }

        [Required]
        public int BankCustomerId { get; set; }

        [Required]
        [StringLength(12, MinimumLength = 12)]
        public string CardNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(4)]
        public string LastFourDigits { get; set; } = string.Empty;

        [Required]
        [StringLength(5)]
        public string ExpiryMonthYear { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public BankCustomer? BankCustomer { get; set; }
    }
}