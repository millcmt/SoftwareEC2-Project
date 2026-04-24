using System.ComponentModel.DataAnnotations;

namespace BnsBankingApp.ViewModels
{
    public class TransactionsIndexViewModel
    {
        [Display(Name = "Search")]
        public string? SearchTerm { get; set; }

        public List<TransactionListItemViewModel> Transactions { get; set; } = new();
    }
}