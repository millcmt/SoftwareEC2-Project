using System.ComponentModel.DataAnnotations;
using PrimeSoftSolutions.Models;

namespace PrimeSoftSolutions.ViewModels
{
    public class CheckoutViewModel
    {
        public List<CheckoutItemViewModel> CartItems { get; set; } = new();

        public List<ShippingAddress> ShippingAddresses { get; set; } = new();
        public List<PaymentMethod> PaymentMethods { get; set; } = new();

        [Required]
        [Display(Name = "Shipping Address")]
        public int SelectedShippingAddressId { get; set; }

        [Required]
        [Display(Name = "Payment Method")]
        public int SelectedPaymentMethodId { get; set; }

        public decimal Subtotal { get; set; }
        public decimal TotalAmount { get; set; }
    }
}