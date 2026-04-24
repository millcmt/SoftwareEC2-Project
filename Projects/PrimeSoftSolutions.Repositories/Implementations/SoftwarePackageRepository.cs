using Microsoft.EntityFrameworkCore;
using PrimeSoftSolutions.Models;
using PrimeSoftSolutions.Repositories.Data;
using PrimeSoftSolutions.Repositories.Interfaces;

namespace PrimeSoftSolutions.Repositories.Implementations
{
    /// <summary>
    /// Handles database operations
    /// for SoftwarePackage records.
    /// </summary>
    public class SoftwarePackageRepository : ISoftwarePackageRepository
    {
        // Database context
        private readonly ApplicationDbContext _context;

        public SoftwarePackageRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Returns all software packages.
        /// Filters by search text if provided.
        /// </summary>
        public async Task<IEnumerable<SoftwarePackage>> GetAllAsync(string? search = null)
        {
            var query = _context.SoftwarePackages.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                query = query.Where(x =>
                    x.Brand.Contains(search) ||
                    x.Model.Contains(search));
            }

            return await query
                .OrderByDescending(x => x.Id)
                .ToListAsync();
        }

        /// <summary>
        /// Returns a single software package by ID.
        /// </summary>
        public async Task<SoftwarePackage?> GetByIdAsync(int id)
        {
            return await _context.SoftwarePackages
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        /// <summary>
        /// Adds a new software package to the database.
        /// </summary>
        public async Task AddAsync(SoftwarePackage softwarePackage)
        {
            _context.SoftwarePackages.Add(softwarePackage);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Updates an existing software package.
        /// </summary>
        public async Task UpdateAsync(SoftwarePackage softwarePackage)
        {
            _context.SoftwarePackages.Update(softwarePackage);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Deletes a software package by ID.
        /// </summary>
        public async Task DeleteAsync(int id)
        {
            var item = await _context.SoftwarePackages.FindAsync(id);

            if (item != null)
            {
                _context.SoftwarePackages.Remove(item);
                await _context.SaveChangesAsync();
            }
        }

        /// <summary>
        /// Checks if a software package exists.
        /// </summary>
        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.SoftwarePackages.AnyAsync(x => x.Id == id);
        }
    }
}