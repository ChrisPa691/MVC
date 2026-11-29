namespace MvcMovie.Models;

public class Reservation
{
    public int Bookingid { get; set; }
    public int Fkboatid { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    public Boat Boat { get; set; } = null!;
    public ICollection<CustomerReservation> Customers { get; set; } = new List<CustomerReservation>();
}
