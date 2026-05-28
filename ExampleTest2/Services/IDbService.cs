using ExampleTest2.DTOs;

namespace ExampleTest2.Services;

public interface IDbService
{
    Task<List<GuestDto>> GetGuests(string? lastName);
    Task CreateGuestWithBooking(CreateGuestDto dto);
}
