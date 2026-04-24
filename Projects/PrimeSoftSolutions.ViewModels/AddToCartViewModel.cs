using System.ComponentModel.DataAnnotations;

namespace PrimeSoftSolutions.ViewModels
{
    public class AddToCartViewModel
    {
        public int SoftwarePackageId { get; set; }

        [Range(1, 100)]
        public int Quantity { get; set; } = 1;
    }
}