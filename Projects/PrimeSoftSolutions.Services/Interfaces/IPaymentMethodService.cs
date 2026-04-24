using PrimeSoftSolutions.Models;
using PrimeSoftSolutions.ViewModels;

namespace PrimeSoftSolutions.Services.Interfaces
{
    public interface IPaymentMethodService
    {
        Task<List<PaymentMethod>> GetCustomerPaymentMethodsAsync(int userId);
        Task<PaymentMethod?> GetPaymentMethodByIdAsync(int id, int userId);
        Task<PaymentMethod?> GetDefaultPaymentMethodAsync(int userId);
        Task AddPaymentMethodAsync(int userId, PaymentMethodViewModel model);
        Task UpdatePaymentMethodAsync(int userId, PaymentMethodViewModel model);
        Task DeletePaymentMethodAsync(int id, int userId);
        Task SetDefaultPaymentMethodAsync(int id, int userId);
    }
}