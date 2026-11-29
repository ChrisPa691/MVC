namespace MvcMovie.Models;

public class BoatRating
{
    public int Ratingid { get; set; }
    public int Fkcustomerid { get; set; }
    public int Fkboatid { get; set; }
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;

    public Customer Customer { get; set; } = null!;
    public Boat Boat { get; set; } = null!;
}
