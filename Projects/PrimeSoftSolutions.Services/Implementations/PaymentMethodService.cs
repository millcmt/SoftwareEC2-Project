using PrimeSoftSolutions.Models;
using PrimeSoftSolutions.Repositories.Interfaces;
using PrimeSoftSolutions.Services.Interfaces;
using PrimeSoftSolutions.ViewModels;

namespace PrimeSoftSolutions.Services
{
    public class PaymentMethodService : IPaymentMethodService
    {
        private readonly IPaymentMethodRepository _repository;

        public PaymentMethodService(IPaymentMethodRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<PaymentMethod>> GetCustomerPaymentMethodsAsync(int userId)
        {
            return await _repository.GetByCustomerIdAsync(userId);
        }

        public async Task<PaymentMethod?> GetPaymentMethodByIdAsync(int id, int userId)
        {
            var paymentMethod = await _repository.GetByIdAsync(id);

            if (paymentMethod == null || paymentMethod.UserAccountId != userId)
                return null;

            return paymentMethod;
        }

        public async Task<PaymentMethod?> GetDefaultPaymentMethodAsync(int userId)
        {
            return await _repository.GetDefaultPaymentMethodAsync(userId);
        }

        public async Task AddPaymentMethodAsync(int userId, PaymentMethodViewModel model)
        {
            var existingMethods = await _repository.GetByCustomerIdAsync(userId);
            bool shouldBeDefault = model.IsDefault || !existingMethods.Any();

            if (shouldBeDefault)
            {
                foreach (var item in existingMethods)
                {
                    item.IsDefault = false;
                    await _repository.UpdateAsync(item);
                }
            }

            string cleanedCardNumber = CleanCardNumber(model.CardNumber);

            var paymentMethod = new PaymentMethod
            {
                UserAccountId = userId,
                PaymentType = model.PaymentType,
                Provider = model.Provider,
                CardHolderName = model.CardHolderName,
                LastFourDigits = cleanedCardNumber.Substring(cleanedCardNumber.Length - 4),
                ExpiryMonthYear = $"{model.ExpiryMonth:D2}/{model.ExpiryYear % 100:D2}",
                BillingEmail = model.BillingEmail,
                BillingPhoneNumber = model.BillingPhoneNumber,
                IsDefault = shouldBeDefault,
                CreatedAt = DateTime.Now
            };

            await _repository.AddAsync(paymentMethod);
            await _repository.SaveChangesAsync();
        }

        public async Task UpdatePaymentMethodAsync(int userId, PaymentMethodViewModel model)
        {
            var paymentMethod = await _repository.GetByIdAsync(model.Id);

            if (paymentMethod == null || paymentMethod.UserAccountId != userId)
                return;

            if (model.IsDefault)
            {
                var existingMethods = await _repository.GetByCustomerIdAsync(userId);
                foreach (var item in existingMethods)
                {
                    item.IsDefault = false;
                    await _repository.UpdateAsync(item);
                }
            }

            string cleanedCardNumber = CleanCardNumber(model.CardNumber);

            paymentMethod.PaymentType = model.PaymentType;
            paymentMethod.Provider = model.Provider;
            paymentMethod.CardHolderName = model.CardHolderName;
            paymentMethod.LastFourDigits = cleanedCardNumber.Substring(cleanedCardNumber.Length - 4);
            paymentMethod.ExpiryMonthYear = $"{model.ExpiryMonth:D2}/{model.ExpiryYear % 100:D2}";
            paymentMethod.BillingEmail = model.BillingEmail;
            paymentMethod.BillingPhoneNumber = model.BillingPhoneNumber;
            paymentMethod.IsDefault = model.IsDefault;

            await _repository.UpdateAsync(paymentMethod);
            await _repository.SaveChangesAsync();
        }

        public async Task DeletePaymentMethodAsync(int id, int userId)
        {
            var paymentMethod = await _repository.GetByIdAsync(id);

            if (paymentMethod == null || paymentMethod.UserAccountId != userId)
                return;

            bool wasDefault = paymentMethod.IsDefault;

            await _repository.DeleteAsync(paymentMethod);
            await _repository.SaveChangesAsync();

            if (wasDefault)
            {
                var remainingMethods = await _repository.GetByCustomerIdAsync(userId);

                if (remainingMethods.Any())
                {
                    var newDefault = remainingMethods.First();
                    newDefault.IsDefault = true;
                    await _repository.UpdateAsync(newDefault);
                    await _repository.SaveChangesAsync();
                }
            }
        }

        public async Task SetDefaultPaymentMethodAsync(int id, int userId)
        {
            var methods = await _repository.GetByCustomerIdAsync(userId);

            foreach (var method in methods)
            {
                method.IsDefault = method.Id == id;
                await _repository.UpdateAsync(method);
            }

            await _repository.SaveChangesAsync();
        }

        private string CleanCardNumber(string cardNumber)
        {
            return (cardNumber ?? string.Empty).Replace(" ", "").Replace("-", "");
        }
    }
}