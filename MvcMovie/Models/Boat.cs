namespace MvcMovie.Models;

public class Boat
{
    public int Boatid { get; set; }
    public int Fkcategoryid { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Fkcolourid { get; set; }
    public float HourRate { get; set; }
    public float DailyRate { get; set; }

    public Category Category { get; set; } = null!;
    public BoatColour Colour { get; set; } = null!;
    public ICollection<BoatRating> BoatRatings { get; set; } = new List<BoatRating>();
    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}
