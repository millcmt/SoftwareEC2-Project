using System.ComponentModel.DataAnnotations;

namespace PrimeSoftSolutions.Models
{
    public class CartItem
    {
        public int Id { get; set; }

        [Required]
        public int UserAccountId { get; set; }

        [Required]
        public int SoftwarePackageId { get; set; }

        [Range(1, 100)]
        public int Quantity { get; set; }

        public bool IsSavedForLater { get; set; } = false;

        public UserAccount? UserAccount { get; set; }
        public SoftwarePackage? SoftwarePackage { get; set; }
    }
}
