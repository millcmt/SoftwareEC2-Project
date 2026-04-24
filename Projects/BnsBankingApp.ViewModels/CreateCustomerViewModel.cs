using System.ComponentModel.DataAnnotations;

namespace BnsBankingApp.ViewModels
{
    public class CreateCustomerViewModel
    {
        [Required]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [Phone]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        public string Address { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Account Type")]
        public string AccountType { get; set; } = "Checking";

        [Required]
        [Range(typeof(decimal), "10000", "999999999")]
        [Display(Name = "Opening Balance")]
        public decimal OpeningBalance { get; set; } = 10000;
    }
}