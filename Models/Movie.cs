namespace CinemaTicketApp.Models
{
    public class Movie
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty; // Uyarı çözümü

        public int Duration { get; set; } // dakika cinsinden

        public string Description { get; set; } = string.Empty; // Uyarı çözümü

        public string Genre { get; set; } = string.Empty; // Hata çözümü
    }
}
