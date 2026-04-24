using System;
using System.ComponentModel.DataAnnotations;

namespace PrimeSoftSolutions.Models
{
    public class PaymentMethod
    {
        public int Id { get; set; }

        [Required]
        public int UserAccountId { get; set; }

        [Required]
        [StringLength(50)]
        public string PaymentType { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Provider { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string CardHolderName { get; set; } = string.Empty;

        [Required]
        [StringLength(4)]
        public string LastFourDigits { get; set; } = string.Empty;

        [Required]
        [StringLength(5)]
        public string ExpiryMonthYear { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string BillingEmail { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string BillingPhoneNumber { get; set; } = string.Empty;

        public bool IsDefault { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}