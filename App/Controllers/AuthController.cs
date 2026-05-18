using BLL.Services;
using Microsoft.AspNetCore.Mvc;

namespace App.Controllers
{
    public class AuthController : Controller
    {
        private readonly AdminAuthService authService;

        public AuthController(AdminAuthService authService)
        {
            this.authService = authService;
        }

        [HttpGet]
        public IActionResult Login()
        {

            if (HttpContext.Session.GetString("Uname") != null)
            {
                return RedirectToAction("Index", "Doctor");
            }

            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            if (HttpContext.Session.GetString("Uname") != null)
            {
                return RedirectToAction("Index", "Doctor");
            }

            if (authService.ValidateAdminLogin(username, password))
            {

                HttpContext.Session.SetString("Uname", username);

                return RedirectToAction("Index", "Doctor");
            }

            ViewBag.Err = "Invalid Admin Username or Password.";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
