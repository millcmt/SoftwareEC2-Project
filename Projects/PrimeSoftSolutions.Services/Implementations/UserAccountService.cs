using PrimeSoftSolutions.Models;
using PrimeSoftSolutions.Repositories.Interfaces;
using PrimeSoftSolutions.Services.Interfaces;
using PrimeSoftSolutions.ViewModels;
using System.Security.Cryptography;
using System.Text;

namespace PrimeSoftSolutions.Services.Implementations
{
    public class UserAccountService : IUserAccountService
    {
        private readonly IUserAccountRepository _repository;

        public UserAccountService(IUserAccountRepository repository)
        {
            _repository = repository;
        }

        public async Task<UserAccount?> AuthenticateAsync(string email, string password)
        {
            var user = await _repository.GetByEmailAsync(email.Trim());
            if (user == null) return null;

            var hashedPassword = HashPassword(password);

            if (user.PasswordHash != hashedPassword)
                return null;

            return user;
        }

        public async Task<bool> RegisterCustomerAsync(RegisterCustomerViewModel viewModel)
        {
            if (await _repository.EmailExistsAsync(viewModel.Email))
                return false;

            var user = new UserAccount
            {
                FirstName = viewModel.FirstName,
                LastName = viewModel.LastName,
                Email = viewModel.Email,
                PasswordHash = HashPassword(viewModel.Password),
                Role = "Customer",
                IsActive = true
            };

            await _repository.AddAsync(user);
            return true;
        }

        public async Task<bool> AdminCreateUserAsync(RegisterCustomerViewModel viewModel, string role)
        {
            if (await _repository.EmailExistsAsync(viewModel.Email))
                return false;

            var user = new UserAccount
            {
                FirstName = viewModel.FirstName,
                LastName = viewModel.LastName,
                Email = viewModel.Email,
                PasswordHash = HashPassword(viewModel.Password),
                Role = role,
                IsActive = true
            };

            await _repository.AddAsync(user);
            return true;
        }

        public async Task<IEnumerable<UserAccount>> GetAllAsync(string? role = null)
        {
            return await _repository.GetAllAsync(role);
        }

        public async Task<UserAccount?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task UpdateRoleAsync(int id, string role)
        {
            var user = await _repository.GetByIdAsync(id);
            if (user == null) return;

            user.Role = role;
            await _repository.UpdateAsync(user);
        }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _repository.EmailExistsAsync(email);
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }
    }
}