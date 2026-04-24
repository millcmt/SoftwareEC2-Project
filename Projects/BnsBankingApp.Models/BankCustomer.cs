using System.ComponentModel.DataAnnotations;

namespace BnsBankingApp.Models
{
    public class BankCustomer
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        [StringLength(120)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string Address { get; set; } = string.Empty;

        [Required]
        [StringLength(7, MinimumLength = 7)]
        public string AccountNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string AccountType { get; set; } = "Checking";

        [Required]
        [Range(typeof(decimal), "10000", "999999999")]
        public decimal Balance { get; set; }

        [Required]
        [Range(typeof(decimal), "0", "999999999")]
        public decimal AvailableBalance { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ApplicationUser? User { get; set; }
        public ICollection<BankCard> Cards { get; set; } = new List<BankCard>();
        public ICollection<BankTransaction> Transactions { get; set; } = new List<BankTransaction>();
    }
}
