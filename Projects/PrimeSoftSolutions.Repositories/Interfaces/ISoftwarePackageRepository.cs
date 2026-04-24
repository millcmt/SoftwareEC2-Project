using PrimeSoftSolutions.Models;

namespace PrimeSoftSolutions.Repositories.Interfaces
{
    /// <summary>
    /// Defines the data access operations
    /// for SoftwarePackage records.
    /// </summary>
    public interface ISoftwarePackageRepository
    {
        /// <summary>
        /// Returns all software packages.
        /// Can also filter by search text.
        /// </summary>
        Task<IEnumerable<SoftwarePackage>> GetAllAsync(string? search = null);

        /// <summary>
        /// Returns one software package by ID.
        /// </summary>
        Task<SoftwarePackage?> GetByIdAsync(int id);

        /// <summary>
        /// Adds a new software package.
        /// </summary>
        Task AddAsync(SoftwarePackage softwarePackage);

        /// <summary>
        /// Updates an existing software package.
        /// </summary>
        Task UpdateAsync(SoftwarePackage softwarePackage);

        /// <summary>
        /// Deletes a software package by ID.
        /// </summary>
        Task DeleteAsync(int id);

        /// <summary>
        /// Checks if a software package exists.
        /// </summary>
        Task<bool> ExistsAsync(int id);
    }
}