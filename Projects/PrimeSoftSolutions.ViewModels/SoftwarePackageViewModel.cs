using System;
using System.ComponentModel.DataAnnotations;

namespace PrimeSoftSolutions.ViewModels
{
    /// <summary>
    /// This ViewModel is used for Create and Edit forms.
    /// It separates form data from the main database model.
    /// </summary>
    public class SoftwarePackageViewModel
    {
        /// <summary>
        /// Stores the package ID.
        /// Used mainly when editing a record.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Stores the software brand name.
        /// Example: Microsoft or Adobe.
        /// </summary>
        [Required]
        [StringLength(60)]
        public string Brand { get; set; } = string.Empty;

        /// <summary>
        /// Stores the software model or edition.
        /// Example: Microsoft 365 Business Standard.
        /// </summary>
        [Required]
        [StringLength(100)]
        public string Model { get; set; } = string.Empty;

        /// <summary>
        /// Stores the software manufacture or release date.
        /// </summary>
        [Display(Name = "Manufacture Date")]
        [DataType(DataType.Date)]
        [Required]
        public DateTime ManufactureDate { get; set; }

        /// <summary>
        /// Stores the available quantity.
        /// </summary>
        [Required]
        [Range(0, 100000)]
        public int Quantity { get; set; }

        /// <summary>
        /// Stores the software price.
        /// </summary>
        [Required]
        [Range(0.01, 100000000)]
        [DataType(DataType.Currency)]
        public decimal Price { get; set; }

        /// <summary>
        /// Stores the image path for the software package.
        /// </summary>
        [Display(Name = "Image Path")]
        [StringLength(255)]
        public string? Image { get; set; }
    }
}