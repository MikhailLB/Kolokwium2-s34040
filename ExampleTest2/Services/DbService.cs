using ExampleTest2.Data;
using ExampleTest2.DTOs;
using ExampleTest2.Entities;
using ExampleTest2.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace ExampleTest2.Services;

public class DbService : IDbService
{
    private readonly DatabaseContext _context;

    public DbService(DatabaseContext context)
    {
        _context = context;
    }

    public async Task<List<GuestDto>> GetGuests(string? lastName)
    {
        var query = _context.Guests.AsQueryable();

        if (!string.IsNullOrWhiteSpace(lastName))
            query = query.Where(g => g.LastName.Contains(lastName));

        return await query
            .Select(g => new GuestDto
            {
                GuestId = g.GuestId,
                FirstName = g.FirstName,
                LastName = g.LastName,
                Email = g.Email,
                Phone = g.Phone,
                Bookings = g.Bookings.Select(b => new BookingDto
                {
                    BookingId = b.BookingId,
                    CheckIn = b.CheckIn,
                    CheckOut = b.CheckOut,
                    RoomNumber = b.Room.RoomNumber,
                    BookingServices = b.BookingServices.Select(bs => new BookingServiceDto
                    {
                        ServiceDate = bs.ServiceDate,
                        Name = bs.Service.Name,
                        Price = bs.Service.Price
                    }).ToList()
                }).ToList()
            })
            .ToListAsync();
    }

    public async Task CreateGuestWithBooking(CreateGuestDto dto)
    {
        if (dto.Booking.CheckIn > dto.Booking.CheckOut)
            throw new BadRequestException("Check-in date cannot be later than check-out date.");

        using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            var roomExists = await _context.Rooms.AnyAsync(r => r.RoomId == dto.Booking.RoomId);
            if (!roomExists)
                throw new NotFoundException("Room not found.");

            var guest = new Guest
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Phone = dto.Phone,
                Bookings = new List<Booking>
                {
                    new Booking
                    {
                        RoomId = dto.Booking.RoomId,
                        CheckIn = dto.Booking.CheckIn,
                        CheckOut = dto.Booking.CheckOut
                    }
                }
            };

            _context.Guests.Add(guest);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}
