using System.ComponentModel.DataAnnotations;

namespace BnsBankingApp.Models
{
    public class BankTransaction
    {
        public int Id { get; set; }

        [Required]
        public int BankCustomerId { get; set; }

        [Required]
        [StringLength(40)]
        public string TransactionReference { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        public string TransactionType { get; set; } = string.Empty;

        [Required]
        [Range(typeof(decimal), "0.01", "999999999")]
        public decimal Amount { get; set; }

        [Required]
        public decimal BalanceBefore { get; set; }

        [Required]
        public decimal BalanceAfter { get; set; }

        [StringLength(200)]
        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public BankCustomer? BankCustomer { get; set; }
    }
}