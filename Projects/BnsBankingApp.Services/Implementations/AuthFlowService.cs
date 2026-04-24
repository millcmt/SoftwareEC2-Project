using BnsBankingApp.Models;
using BnsBankingApp.Services.Interfaces;
using BnsBankingApp.ViewModels;
using Microsoft.AspNetCore.Identity;

namespace BnsBankingApp.Services.Implementations
{
    public class AuthFlowService : IAuthFlowService
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;

        public AuthFlowService(
            SignInManager<ApplicationUser> signInManager,
            UserManager<ApplicationUser> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        public async Task<(SignInResult Result, ApplicationUser? User)> SignInAsync(LoginViewModel model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null || !user.IsActive)
            {
                return (SignInResult.Failed, null);
            }

            var result = await _signInManager.PasswordSignInAsync(
                user.UserName!,
                model.Password,
                model.RememberMe,
                false);

            return (result, user);
        }

        public async Task<(bool Succeeded, IEnumerable<string> Errors)> ForcePasswordChangeAsync(ForcePasswordChangeViewModel model)
        {
            var user = await _userManager.FindByIdAsync(model.UserId);
            if (user == null)
            {
                return (false, new[] { "User not found." });
            }

            var result = await _userManager.ResetPasswordAsync(user, model.Token, model.NewPassword);
            if (!result.Succeeded)
            {
                return (false, result.Errors.Select(x => x.Description));
            }

            user.MustChangePassword = false;
            await _userManager.UpdateAsync(user);

            return (true, Array.Empty<string>());
        }
    }
}