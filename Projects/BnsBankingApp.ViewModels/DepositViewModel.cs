using System.ComponentModel.DataAnnotations;

namespace BnsBankingApp.ViewModels
{
    public class DepositViewModel
    {
        [Required]
        public int CustomerId { get; set; }

        [Display(Name = "Customer Name")]
        public string CustomerName { get; set; } = string.Empty;

        [Display(Name = "Account Number")]
        public string AccountNumber { get; set; } = string.Empty;

        [Required]
        [Range(typeof(decimal), "0.01", "999999999")]
        [Display(Name = "Deposit Amount")]
        public decimal Amount { get; set; }

        [StringLength(200)]
        [Display(Name = "Description")]
        public string? Description { get; set; }
    }
}