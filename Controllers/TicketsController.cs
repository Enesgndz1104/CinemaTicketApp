using Microsoft.AspNetCore.Mvc;
using CinemaTicketApp.Models;
using CinemaTicketApp.Data;

namespace CinemaTicketApp.Controllers
{
    public class TicketsController : Controller
    {
        public IActionResult Index()
        {
            return View(StaticData.Tickets);
        }

        public IActionResult Buy(int movieId)
        {
            var movie = StaticData.Movies.FirstOrDefault(m => m.Id == movieId);
            if (movie == null) return NotFound();

            var ticket = new Ticket
            {
                MovieId = movie.Id,
                Movie = movie,
                PurchaseDate = DateTime.Now
            };

            return View(ticket);
        }

        [HttpPost]
        public IActionResult Buy(Ticket ticket)
        {
            ticket.Id = StaticData.Tickets.Count + 1;
            ticket.PurchaseDate = DateTime.Now;
            ticket.Movie = StaticData.Movies.FirstOrDefault(m => m.Id == ticket.MovieId);

            StaticData.Tickets.Add(ticket);
            return RedirectToAction("Index", "Movies");
        }
    }
}