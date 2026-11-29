using Microsoft.AspNetCore.Mvc;
using MvcMovie.Models;

namespace MvcMovie.Controllers;

[ApiController]
[Route("api/database")]
public class DatabaseController : ControllerBase
{
    private readonly FredHireABoatContext _context;

    public DatabaseController(FredHireABoatContext context)
    {
        _context = context;
    }

    [HttpGet("status")]
    public async Task<IActionResult> Status()
    {
        try
        {
            var connected = await _context.Database.CanConnectAsync();
            return connected
                ? Ok(new { connected = true, database = "fred_hire_a_boat" })
                : StatusCode(503, new { connected = false, database = "fred_hire_a_boat" });
        }
        catch (Exception exception)
        {
            return StatusCode(503, new
            {
                connected = false,
                database = "fred_hire_a_boat",
                error = exception.Message
            });
        }
    }
}
