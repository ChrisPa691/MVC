namespace MvcMovie.Models;

public class Customer
{
    public int Customerid { get; set; }
    public string Surname { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Telephone { get; set; } = string.Empty;
    public bool Licence { get; set; }
    public string? Passcode { get; set; }

    public ICollection<BoatRating> BoatRatings { get; set; } = new List<BoatRating>();
    public ICollection<CustomerReservation> Reservations { get; set; } = new List<CustomerReservation>();
}
