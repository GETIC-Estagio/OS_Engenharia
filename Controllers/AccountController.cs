using AspNetCoreGeneratedDocument;
using Microsoft.AspNetCore.Mvc;
using OS_Engenharia.Models.ViewModel;

namespace OS_Engenharia.Controllers
{
    public class AccountController : Controller
    {
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if(ModelState.IsValid)
            {
                return RedirectToAction("Index", "Home");
            }
            else
            {
                return View(model);
            }
        }
    }
}
