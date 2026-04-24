namespace PrimeSoftSolutions.ViewModels
{
    public class PaymentValidationResult
    {
        public bool IsValid { get; set; }
        public bool IsApproved { get; set; }
        public string Message { get; set; } = string.Empty;
        public string Provider { get; set; } = string.Empty;
    }
}