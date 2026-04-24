using BnsBankingApp.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BnsBankingApp.Web.Controllers
{
    [Authorize(Roles = $"{RoleNames.Administrator},{RoleNames.Teller},{RoleNames.Customer}")]
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}