using Microsoft.AspNetCore.Mvc;

namespace mvc2.controllers
{
    public class AccountController1 : Controller
    { public IActionResult SignIn()
        {
            return View();
        }
        public IActionResult Register()
        {
            return View(); 
        }
    }
}
    



    
       