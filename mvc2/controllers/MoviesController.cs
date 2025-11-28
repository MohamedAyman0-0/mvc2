using Microsoft.AspNetCore.Mvc;
using mvc2.Models;

namespace mvc2.controllers
{
    public class MoviesController : Controller 
    {
        //baseUrl/movies/DeleteMovie
        [NonAction]
        public void DeleteMovie()
        {
        }
        //baseUrl/movies/Index
        public string Index()
        {
            return "Hello from Index!";
        }

        #region Ex01
        //baseUrl/movies/GetMovie?Id=10&name=abc
        //[HttpGet]
        //public ContentResult GetMovie(int? id,string name)
        //{
        //  //  return $"Movie Id = {id} , Name = {name}";
        //  ContentResult Result = new ContentResult();
        //    Result.Content = $"Movie Id = {id}<br> , Name = {name}";
        //    Result.ContentType = "text/html";
        //    Result.StatusCode = 600;

        //    return Result;

        //} 
        #endregion
        [HttpGet]
        public IActionResult GetMovie(int? id, string name)
        {
            //id=0 => Bad result
            //Id <10 => Not Found
            //Id >=10 =>Movie
            if (id == 0)
            {
                //Bad Request
                // return new BadRequestResult();
                return BadRequest();
            }
            else if (id < 10)
            {
                return NotFound();
            }
            else
            {
                return Content($"Movie Id = {id} , Name = {name}");
            }
        }
        //baseUrl/movies/TestRedirect
        public IActionResult TestRedirect()
        {
            return RedirectToRoute("Default", new { Controller = "Movies", Action = "GetMovie" });
            // return RedirectToAction(nameof (GetMovie), "Movies", new { id = 10, name = "Hamada" });
            //  return Redirect("https://www.netflix.com/eg-en/");
            // return Redirect("https://localhost:7270/movies/GetMovie/10");

        }
        //baseUrl/movies/TestModelBinding
        [HttpPost]
        public IActionResult TestModelBinding([FromRoute] int Id, string Name)
        {
            return Content($"Hello {Name} your Id: {Id}");
        }

        [HttpGet]
        public IActionResult AddMovie(int Id, Movie movie, String Title)
        {
            if (movie == null)
            {
                return BadRequest();
            }
            return Content($"Movie Id:{movie.Id} , Name: {movie.Title}");
        }

        public IActionResult TestCollection(int[] arr)
        {
            return Content("Test");

        }
    }

}
