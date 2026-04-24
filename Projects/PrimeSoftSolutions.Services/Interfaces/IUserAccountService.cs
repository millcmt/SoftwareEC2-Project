using PrimeSoftSolutions.Models;
using PrimeSoftSolutions.ViewModels;

namespace PrimeSoftSolutions.Services.Interfaces
{
    public interface IUserAccountService
    {
        Task<UserAccount?> AuthenticateAsync(string email, string password);
        Task<bool> RegisterCustomerAsync(RegisterCustomerViewModel viewModel);
        Task<bool> AdminCreateUserAsync(RegisterCustomerViewModel viewModel, string role);
        Task<IEnumerable<UserAccount>> GetAllAsync(string? role = null);
        Task<UserAccount?> GetByIdAsync(int id);
        Task UpdateRoleAsync(int id, string role);
        Task DeleteAsync(int id);
        Task<bool> EmailExistsAsync(string email);
    }
}