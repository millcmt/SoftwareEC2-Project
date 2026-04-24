using System.Text.RegularExpressions;
using PrimeSoftSolutions.ViewModels;

namespace PrimeSoftSolutions.Services
{
    public class PaymentValidationService : IPaymentValidationService
    {
        public PaymentValidationResult ValidatePaymentDetails(PaymentMethodViewModel model)
        {
            var result = new PaymentValidationResult();

            string cleanedCardNumber = CleanCardNumber(model.CardNumber);

            if (string.IsNullOrWhiteSpace(cleanedCardNumber) || !cleanedCardNumber.All(char.IsDigit))
            {
                result.IsValid = false;
                result.IsApproved = false;
                result.Message = "Card number must contain digits only.";
                return result;
            }

            if (cleanedCardNumber.Length < 13 || cleanedCardNumber.Length > 19)
            {
                result.IsValid = false;
                result.IsApproved = false;
                result.Message = "Card number length is invalid.";
                return result;
            }

            if (!IsLuhnValid(cleanedCardNumber))
            {
                result.IsValid = false;
                result.IsApproved = false;
                result.Message = "Card number failed validation.";
                return result;
            }

            if (!IsExpiryValid(model.ExpiryMonth, model.ExpiryYear))
            {
                result.IsValid = false;
                result.IsApproved = false;
                result.Message = "Card is expired.";
                return result;
            }

            if (!Regex.IsMatch(model.CVV ?? string.Empty, @"^\d{3,4}$"))
            {
                result.IsValid = false;
                result.IsApproved = false;
                result.Message = "CVV must be 3 or 4 digits.";
                return result;
            }

            var detectedProvider = DetectProvider(cleanedCardNumber);

            if (string.IsNullOrWhiteSpace(detectedProvider))
            {
                result.IsValid = false;
                result.IsApproved = false;
                result.Message = "Card provider could not be identified.";
                return result;
            }

            result.Provider = detectedProvider;

            if (!string.IsNullOrWhiteSpace(model.Provider) &&
                !model.Provider.Equals(detectedProvider, StringComparison.OrdinalIgnoreCase))
            {
                result.IsValid = false;
                result.IsApproved = false;
                result.Message = $"Card number does not match selected provider ({detectedProvider}).";
                return result;
            }

            if (model.CVV == "000")
            {
                result.IsValid = true;
                result.IsApproved = false;
                result.Message = "Payment was declined by issuer.";
                return result;
            }

            if (cleanedCardNumber.EndsWith("0000"))
            {
                result.IsValid = true;
                result.IsApproved = false;
                result.Message = "Issuer unavailable. Please try again.";
                return result;
            }

            result.IsValid = true;
            result.IsApproved = true;
            result.Message = "Payment details validated successfully.";
            return result;
        }

        private string CleanCardNumber(string cardNumber)
        {
            return (cardNumber ?? string.Empty).Replace(" ", "").Replace("-", "");
        }

        private bool IsExpiryValid(int month, int year)
        {
            var now = DateTime.Now;
            if (year < now.Year) return false;
            if (year == now.Year && month < now.Month) return false;
            return true;
        }

        private string DetectProvider(string cardNumber)
        {
            if (cardNumber.StartsWith("4"))
                return "Visa";

            if (cardNumber.StartsWith("5"))
                return "Mastercard";

            return string.Empty;
        }

        private bool IsLuhnValid(string cardNumber)
        {
            int sum = 0;
            bool alternate = false;

            for (int i = cardNumber.Length - 1; i >= 0; i--)
            {
                int n = cardNumber[i] - '0';

                if (alternate)
                {
                    n *= 2;
                    if (n > 9)
                        n -= 9;
                }

                sum += n;
                alternate = !alternate;
            }

            return sum % 10 == 0;
        }
    }
}