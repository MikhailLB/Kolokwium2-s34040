using ExampleTest2.DTOs;
using ExampleTest2.Exceptions;
using ExampleTest2.Services;
using Microsoft.AspNetCore.Mvc;

namespace ExampleTest2.Controllers;

[ApiController]
[Route("api/guests")]
public class GuestsController : ControllerBase
{
    private readonly IDbService _dbService;

    public GuestsController(IDbService dbService)
    {
        _dbService = dbService;
    }

    [HttpGet]
    public async Task<IActionResult> GetGuests([FromQuery] string? lastName)
    {
        var guests = await _dbService.GetGuests(lastName);
        return Ok(guests);
    }

    [HttpPost]
    public async Task<IActionResult> CreateGuest(CreateGuestDto dto)
    {
        try
        {
            await _dbService.CreateGuestWithBooking(dto);
            return StatusCode(StatusCodes.Status201Created);
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
        catch (BadRequestException e)
        {
            return BadRequest(e.Message);
        }
    }
}
