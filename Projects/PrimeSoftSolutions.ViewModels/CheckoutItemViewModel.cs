namespace PrimeSoftSolutions.ViewModels
{
    public class CheckoutItemViewModel
    {
        public int SoftwarePackageId { get; set; }
        public string SoftwareName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal => Quantity * UnitPrice;
    }
}