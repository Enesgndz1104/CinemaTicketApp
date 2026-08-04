using CinemaTicketApp.Models;

namespace CinemaTicketApp.Data
{
    public static class StaticData
    {
        public static List<Movie> Movies { get; } = new()
        {
            new Movie { Id = 1, Title = "Matrix", Genre = "Bilim Kurgu", Duration = 136 },
            new Movie { Id = 2, Title = "Inception", Genre = "Aksiyon", Duration = 148 },
            new Movie { Id = 3, Title = "Interstellar", Genre = "Bilim Kurgu", Duration = 169 }
        };

        public static List<Ticket> Tickets { get; } = new();
    }
}