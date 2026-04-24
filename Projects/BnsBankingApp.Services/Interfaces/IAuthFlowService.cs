using BnsBankingApp.Models;
using BnsBankingApp.ViewModels;
using Microsoft.AspNetCore.Identity;

namespace BnsBankingApp.Services.Interfaces
{
    public interface IAuthFlowService
    {
        Task<(SignInResult Result, ApplicationUser? User)> SignInAsync(LoginViewModel model);
        Task<(bool Succeeded, IEnumerable<string> Errors)> ForcePasswordChangeAsync(ForcePasswordChangeViewModel model);
    }
}