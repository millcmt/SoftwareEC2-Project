using System;
using System.ComponentModel.DataAnnotations;

namespace PrimeSoftSolutions.Models
{
    public class Order
    {
        public int Id { get; set; }

        [Required]
        public string OrderNumber { get; set; } = string.Empty;

        [Required]
        public int UserAccountId { get; set; }

        [Required]
        public int ShippingAddressId { get; set; }

        [Required]
        public int PaymentMethodId { get; set; }

        [Required]
        public decimal Subtotal { get; set; }

        [Required]
        public decimal TotalAmount { get; set; }

        [Required]
        [StringLength(50)]
        public string OrderStatus { get; set; } = "Pending";

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}