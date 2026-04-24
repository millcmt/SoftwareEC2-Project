using BnsBankingApp.Models;

namespace BnsBankingApp.ViewModels
{
    public class CustomerDetailsViewModel
    {
        public BankCustomer Customer { get; set; } = null!;
        public List<BankCard> Cards { get; set; } = new();
        public List<BankTransaction> RecentTransactions { get; set; } = new();
    }
}