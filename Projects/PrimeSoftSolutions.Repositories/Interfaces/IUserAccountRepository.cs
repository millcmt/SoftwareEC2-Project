using PrimeSoftSolutions.Models;

namespace PrimeSoftSolutions.Repositories.Interfaces
{
    public interface IUserAccountRepository
    {
        Task<UserAccount?> GetByEmailAsync(string email);
        Task<UserAccount?> GetByIdAsync(int id);
        Task<IEnumerable<UserAccount>> GetAllAsync(string? role = null);
        Task AddAsync(UserAccount userAccount);
        Task UpdateAsync(UserAccount userAccount);
        Task DeleteAsync(int id);
        Task<bool> EmailExistsAsync(string email);
    }
}