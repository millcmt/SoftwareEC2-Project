using PrimeSoftSolutions.Models;

namespace PrimeSoftSolutions.Repositories.Interfaces
{
    public interface IPaymentMethodRepository
    {
        Task<List<PaymentMethod>> GetByCustomerIdAsync(int userId);
        Task<PaymentMethod?> GetByIdAsync(int id);
        Task<PaymentMethod?> GetDefaultPaymentMethodAsync(int userId);
        Task AddAsync(PaymentMethod paymentMethod);
        Task UpdateAsync(PaymentMethod paymentMethod);
        Task DeleteAsync(PaymentMethod paymentMethod);
        Task SaveChangesAsync();
    }
}