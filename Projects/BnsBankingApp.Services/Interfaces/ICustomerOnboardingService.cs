using BnsBankingApp.ViewModels;

namespace BnsBankingApp.Services.Interfaces
{
    public interface ICustomerOnboardingService
    {
        Task<(bool Succeeded, string Message, string TempPassword)> CreateCustomerAsync(CreateCustomerViewModel model);
    }
}