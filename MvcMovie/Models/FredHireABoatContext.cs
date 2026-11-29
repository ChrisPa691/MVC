using Microsoft.EntityFrameworkCore;

namespace MvcMovie.Models;

public class FredHireABoatContext : DbContext
{
    public FredHireABoatContext(DbContextOptions<FredHireABoatContext> options)
        : base(options)
    {
    }
}
