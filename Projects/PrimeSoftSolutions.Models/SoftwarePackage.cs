using System;
using System.ComponentModel.DataAnnotations;

namespace PrimeSoftSolutions.Models
{
    public class SoftwarePackage
    {
        public int Id { get; set; }

        [Required]
        [StringLength(60)]
        public string Brand { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Model { get; set; } = string.Empty;

        [Display(Name = "Manufacture Date")]
        [DataType(DataType.Date)]
        [Required]
        public DateTime ManufactureDate { get; set; }

        [Required]
        [Range(0, 100000)]
        public int Quantity { get; set; }

        [Required]
        [Range(0.01, 100000000)]
        [DataType(DataType.Currency)]
        public decimal Price { get; set; }

        [Display(Name = "Image Path")]
        [StringLength(255)]
        public string? Image { get; set; }
    }
}
