using PrimeSoftSolutions.Models;

namespace PrimeSoftSolutions.Services.Interfaces
{
    /// <summary>
    /// Defines the business logic operations
    /// for SoftwarePackage records.
    /// </summary>
    public interface ISoftwarePackageService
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
        /// Creates a new software package.
        /// </summary>
        Task CreateAsync(SoftwarePackage softwarePackage);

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