using System.ComponentModel.DataAnnotations;

namespace PrimeSoftSolutions.ViewModels
{
    public class PaymentMethodViewModel
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Payment Type")]
        public string PaymentType { get; set; } = "Card";

        [Required]
        [Display(Name = "Card Provider")]
        public string Provider { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Cardholder Name")]
        public string CardHolderName { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Card Number")]
        public string CardNumber { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Expiry Month")]
        [Range(1, 12)]
        public int ExpiryMonth { get; set; }

        [Required]
        [Display(Name = "Expiry Year")]
        public int ExpiryYear { get; set; }

        [Required]
        [Display(Name = "CVV")]
        [StringLength(4, MinimumLength = 3)]
        public string CVV { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [Display(Name = "Billing Email")]
        public string BillingEmail { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Billing Phone Number")]
        public string BillingPhoneNumber { get; set; } = string.Empty;

        [Display(Name = "Set as Default Payment Method")]
        public bool IsDefault { get; set; }
    }
}