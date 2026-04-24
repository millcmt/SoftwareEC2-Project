using System.ComponentModel.DataAnnotations;

namespace PrimeSoftSolutions.ViewModels
{
    public class ShippingAddressViewModel
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Street Address")]
        public string StreetAddress { get; set; } = string.Empty;

        [Display(Name = "Address Line 2")]
        public string? AddressLine2 { get; set; }

        [Required]
        public string City { get; set; } = string.Empty;

        [Required]
        public string Parish { get; set; } = string.Empty;

        [Display(Name = "Postal Code")]
        public string? PostalCode { get; set; }

        [Required]
        public string Country { get; set; } = "Jamaica";

        [Display(Name = "Set as Default Address")]
        public bool IsDefault { get; set; }
    }
}