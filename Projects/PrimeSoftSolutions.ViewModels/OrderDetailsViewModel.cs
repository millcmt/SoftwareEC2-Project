using PrimeSoftSolutions.Models;

namespace PrimeSoftSolutions.ViewModels
{
    public class OrderDetailsViewModel
    {
        public Order Order { get; set; } = null!;
        public List<OrderItem> OrderItems { get; set; } = new();
    }
}