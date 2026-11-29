namespace MvcMovie.Models;

public class BoatColour
{
    public int Colourid { get; set; }
    public string Name { get; set; } = string.Empty;

    public ICollection<Boat> Boats { get; set; } = new List<Boat>();
}
