using Microsoft.AspNetCore.Identity; // Make sure this line is here
using Microsoft.AspNetCore.Mvc;
using Personal_Expense_Tracker.Models;
using System.Diagnostics;

namespace Personal_Expense_Tracker.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly SignInManager<IdentityUser> _signInManager; // We need this to check login status

        // The constructor MUST ask for SignInManager
        public HomeController(ILogger<HomeController> logger, SignInManager<IdentityUser> signInManager)
        {
            _logger = logger;
            _signInManager = signInManager; // And we must save it
        }

        // This is the main fix
        public IActionResult Index()
        {
            // CHECK IF THE USER IS SIGNED IN
            if (_signInManager.IsSignedIn(User))
            {
                // If they are, send them to the Dashboard
                return RedirectToAction("Index", "Dashboard");
            }

            // If not, show the normal public "Welcome" page
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}