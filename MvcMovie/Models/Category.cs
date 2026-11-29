namespace MvcMovie.Models;

public class Category
{
    public int Categoryid { get; set; }
    public string Name { get; set; } = string.Empty;

    public ICollection<Boat> Boats { get; set; } = new List<Boat>();
}
