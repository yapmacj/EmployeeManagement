using Microsoft.AspNetCore.Mvc;
using EmployeeManagement.Models;

namespace EmployeeManagement.Controllers
{
    public class AccountController : Controller
    {
        [HttpPost]
        public IActionResult Login(AdminLoginModel model)
        {
            if (ModelState.IsValid)
            {
                // Kullanıcı adı ve şifre kontrolü
                if (model.Username == "admin" && model.Password == "password") // Burada kendi doğrulama işleminizi ekleyebilirsiniz
                {
                    
                    // Admin paneline yönlendirme
                    return RedirectToAction("Index", "AdminPanel");
                }
                else
                {
                    // Yanlış giriş uyarısı
                    ModelState.AddModelError("", "Kullanıcı adı veya şifre yanlış.");
                }
            }
            return View(model);
        }

        public IActionResult Login()
        {
            return View();
        }
    }
}
