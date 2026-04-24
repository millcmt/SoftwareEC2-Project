using PrimeSoftSolutions.ViewModels;

namespace PrimeSoftSolutions.Services
{
    public interface IPaymentValidationService
    {
        PaymentValidationResult ValidatePaymentDetails(PaymentMethodViewModel model);
    }
}