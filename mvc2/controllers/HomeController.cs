using Microsoft.AspNetCore.Mvc;

namespace mvc2.controllers
{
    public class HomeController : Controller
    {
        //baseUrl/Home/Index
        public IActionResult Index()
        {
            // return View("Hamada", new Movie()); //=> view named as Hamada ,with Model
            // return View("Hamada"); //=> view named as Hamada
            // return View(new Movie()); //=> view named as Index ,with Model
            // return View();  //=> view named as Index
            return View();
        }

        public IActionResult privacy() 
        { 
            return View();
        }
        public IActionResult AboutUs()
        {
            return View();
        }

    }
}