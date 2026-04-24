namespace BnsBankingApp.Services.Interfaces
{
    public interface IBankNumberService
    {
        Task<string> GenerateAccountNumberAsync();
        Task<string> GenerateBnsCardNumberAsync();
    }
}