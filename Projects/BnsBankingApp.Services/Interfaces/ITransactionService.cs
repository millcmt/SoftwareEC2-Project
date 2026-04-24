using BnsBankingApp.ViewModels;

namespace BnsBankingApp.Services.Interfaces
{
    public interface ITransactionService
    {
        Task<DepositViewModel?> GetDepositFormAsync(int customerId);
        Task<WithdrawViewModel?> GetWithdrawFormAsync(int customerId);
        Task<(bool Succeeded, string Message)> ProcessDepositAsync(DepositViewModel model);
        Task<(bool Succeeded, string Message)> ProcessWithdrawalAsync(WithdrawViewModel model);
    }
}