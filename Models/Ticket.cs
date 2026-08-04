namespace CinemaTicketApp.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        public int MovieId { get; set; }
        public string BuyerName { get; set; } = string.Empty;
        public string SeatNumber { get; set; } = string.Empty;
        public DateTime PurchaseDate { get; set; }
        public Movie? Movie { get; set; }
    }
}