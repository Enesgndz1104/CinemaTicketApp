using Microsoft.AspNetCore.Mvc;
using CinemaTicketApp.Data;

namespace CinemaTicketApp.Controllers
{
    public class MoviesController : Controller
    {
        public IActionResult Index()
        {
            var movies = StaticData.Movies;
            return View(movies);
        }

        public IActionResult Details(int id)
        {
            var movie = StaticData.Movies.FirstOrDefault(m => m.Id == id);
            if (movie == null) return NotFound();
            return View(movie);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Models.Movie movie)
        {
            if (!ModelState.IsValid)
            {
                return View(movie);
            }

            movie.Id = StaticData.Movies.Count == 0 ? 1 : StaticData.Movies.Max(m => m.Id) + 1;
            StaticData.Movies.Add(movie);

            return RedirectToAction("Index");
        }
    }
}