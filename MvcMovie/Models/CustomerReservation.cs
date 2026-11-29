namespace MvcMovie.Models;

public class CustomerReservation
{
    public int ResCustId { get; set; }
    public int Fkcustomerid { get; set; }
    public int Fkbookingid { get; set; }

    public Customer Customer { get; set; } = null!;
    public Reservation Reservation { get; set; } = null!;
}
