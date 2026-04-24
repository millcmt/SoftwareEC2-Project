using PrimeSoftSolutions.Models;
using PrimeSoftSolutions.Repositories.Interfaces;
using PrimeSoftSolutions.Services.Interfaces;

namespace PrimeSoftSolutions.Services.Implementations
{
    /// <summary>
    /// Handles business logic for SoftwarePackage records.
    /// This layer sits between the controller and repository.
    /// </summary>
    public class SoftwarePackageService : ISoftwarePackageService
    {
        // Repository connection
        private readonly ISoftwarePackageRepository _repository;

        public SoftwarePackageService(ISoftwarePackageRepository repository)
        {
            _repository = repository;
        }

        /// <summary>
        /// Returns all software packages.
        /// Can also filter by search text.
        /// </summary>
        public async Task<IEnumerable<SoftwarePackage>> GetAllAsync(string? search = null)
        {
            return await _repository.GetAllAsync(search);
        }

        /// <summary>
        /// Returns one software package by ID.
        /// </summary>
        public async Task<SoftwarePackage?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        /// <summary>
        /// Creates a new software package.
        /// </summary>
        public async Task CreateAsync(SoftwarePackage softwarePackage)
        {
            await _repository.AddAsync(softwarePackage);
        }

        /// <summary>
        /// Updates an existing software package.
        /// </summary>
        public async Task UpdateAsync(SoftwarePackage softwarePackage)
        {
            await _repository.UpdateAsync(softwarePackage);
        }

        /// <summary>
        /// Deletes a software package by ID.
        /// </summary>
        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }

        /// <summary>
        /// Checks if a software package exists.
        /// </summary>
        public async Task<bool> ExistsAsync(int id)
        {
            return await _repository.ExistsAsync(id);
        }
    }
}