using System.Collections.Generic;
using System.Linq;
using PrimeSoftSolutions.Models;

namespace PrimeSoftSolutions.ViewModels
{
    /// <summary>
    /// Used to display the cart page.
    /// Separates active cart items from saved items.
    /// </summary>
    public class CartPageViewModel
    {
        public IEnumerable<CartItem> CartItems { get; set; } = new List<CartItem>();

        public IEnumerable<CartItem> SavedItems { get; set; } = new List<CartItem>();

        public int TotalItems => CartItems?.Sum(x => x.Quantity) ?? 0;

        public decimal Subtotal =>
            CartItems?.Sum(x => (x.SoftwarePackage?.Price ?? 0) * x.Quantity) ?? 0;
    }
}