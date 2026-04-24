using PrimeSoftSolutions.Models;
using PrimeSoftSolutions.Repositories.Interfaces;
using PrimeSoftSolutions.Services.Interfaces;
using PrimeSoftSolutions.ViewModels;

namespace PrimeSoftSolutions.Services
{
    public class ShippingAddressService : IShippingAddressService
    {
        private readonly IShippingAddressRepository _repository;

        public ShippingAddressService(IShippingAddressRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<ShippingAddress>> GetCustomerAddressesAsync(int userId)
        {
            return await _repository.GetByCustomerIdAsync(userId);
        }

        public async Task<ShippingAddress?> GetAddressByIdAsync(int id, int userId)
        {
            var address = await _repository.GetByIdAsync(id);

            if (address == null || address.UserAccountId != userId)
                return null;

            return address;
        }

        public async Task<ShippingAddress?> GetDefaultAddressAsync(int userId)
        {
            return await _repository.GetDefaultAddressAsync(userId);
        }

        public async Task AddAddressAsync(int userId, ShippingAddressViewModel model)
        {
            var existingAddresses = await _repository.GetByCustomerIdAsync(userId);
            bool shouldBeDefault = model.IsDefault || !existingAddresses.Any();

            if (shouldBeDefault)
            {
                foreach (var item in existingAddresses)
                {
                    item.IsDefault = false;
                    await _repository.UpdateAsync(item);
                }
            }

            var address = new ShippingAddress
            {
                UserAccountId = userId,
                FullName = model.FullName,
                PhoneNumber = model.PhoneNumber,
                StreetAddress = model.StreetAddress,
                AddressLine2 = model.AddressLine2,
                City = model.City,
                Parish = model.Parish,
                PostalCode = model.PostalCode,
                Country = model.Country,
                IsDefault = shouldBeDefault,
                CreatedAt = DateTime.Now
            };

            await _repository.AddAsync(address);
            await _repository.SaveChangesAsync();
        }

        public async Task UpdateAddressAsync(int userId, ShippingAddressViewModel model)
        {
            var address = await _repository.GetByIdAsync(model.Id);

            if (address == null || address.UserAccountId != userId)
                return;

            if (model.IsDefault)
            {
                var existingAddresses = await _repository.GetByCustomerIdAsync(userId);
                foreach (var item in existingAddresses)
                {
                    item.IsDefault = false;
                    await _repository.UpdateAsync(item);
                }
            }

            address.FullName = model.FullName;
            address.PhoneNumber = model.PhoneNumber;
            address.StreetAddress = model.StreetAddress;
            address.AddressLine2 = model.AddressLine2;
            address.City = model.City;
            address.Parish = model.Parish;
            address.PostalCode = model.PostalCode;
            address.Country = model.Country;
            address.IsDefault = model.IsDefault;

            await _repository.UpdateAsync(address);
            await _repository.SaveChangesAsync();
        }

        public async Task DeleteAddressAsync(int id, int userId)
        {
            var address = await _repository.GetByIdAsync(id);

            if (address == null || address.UserAccountId != userId)
                return;

            bool wasDefault = address.IsDefault;

            await _repository.DeleteAsync(address);
            await _repository.SaveChangesAsync();

            if (wasDefault)
            {
                var remainingAddresses = await _repository.GetByCustomerIdAsync(userId);

                if (remainingAddresses.Any())
                {
                    var newDefault = remainingAddresses.First();
                    newDefault.IsDefault = true;
                    await _repository.UpdateAsync(newDefault);
                    await _repository.SaveChangesAsync();
                }
            }
        }

        public async Task SetDefaultAddressAsync(int id, int userId)
        {
            var addresses = await _repository.GetByCustomerIdAsync(userId);

            foreach (var address in addresses)
            {
                address.IsDefault = address.Id == id;
                await _repository.UpdateAsync(address);
            }

            await _repository.SaveChangesAsync();
        }
    }
}