using BnsBankingApp.Models;
using BnsBankingApp.ViewModels;

namespace BnsBankingApp.Services.Interfaces
{
    public interface IBankCustomerQueryService
    {
        Task<List<BankCustomer>> GetAllCustomersAsync();
        Task<CustomerDetailsViewModel?> GetCustomerDetailsAsync(int id);
        Task<int> GetCustomerCountAsync();
    }
}