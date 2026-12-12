using Carentix.Application.DTOs;
using Carentix.Application.Interfaces;
using Carentix.Domain.Entities;
using Carentix.Domain.Enums;

namespace Carentix.Application.Services;

public sealed class BookingService(IBookingRepository bookings, ICarRepository cars, ILocationRepository locations) : IBookingService
{
    public async Task<PageResult<BookingResponse>> GetAsync(int page, int pageSize, int? userId, bool isAdmin, BookingStatus? status, DateTime? from, DateTime? to)
    {
        var result = await bookings.GetPageAsync(page, pageSize, userId, isAdmin, status, from, to);
        var items = result.Items.Select(x => new BookingResponse(x.Id, x.RentalVehicleId, $"{x.Vehicle!.Brand} {x.Vehicle.Model}", x.StartDate, x.EndDate, x.TotalPrice, x.Status)).ToList();
        return new PageResult<BookingResponse>(items, result.Page, result.PageSize, result.TotalCount);
    }

    public async Task<BookingResponse> CreateAsync(int userId, CreateBookingRequest request)
    {
        if (request.StartDate >= request.EndDate || request.StartDate < DateTime.UtcNow.Date) throw new InvalidOperationException("Invalid rental dates.");
        var car = await cars.GetByIdAsync(request.CarId) ?? throw new KeyNotFoundException("Car not found.");
        if (car.Status != VehicleStatus.Available) throw new InvalidOperationException("Car is not available.");
        if (await bookings.HasOverlapAsync(car.Id, request.StartDate, request.EndDate)) throw new InvalidOperationException("Car is already booked for selected dates.");
        if (!await locations.ExistsAsync(request.PickupBranchId) || !await locations.ExistsAsync(request.ReturnBranchId)) throw new InvalidOperationException("Rental location not found.");
        var days = Math.Max(1, (int)Math.Ceiling((request.EndDate-request.StartDate).TotalDays));
        var booking = new RentalOrder { CustomerAccountId=userId, RentalVehicleId=car.Id, StartDate=request.StartDate, EndDate=request.EndDate, PickupBranchId=request.PickupBranchId, ReturnBranchId=request.ReturnBranchId, TotalPrice=days*car.PricePerDay, Status=BookingStatus.Pending };
        await bookings.AddAsync(booking); await bookings.SaveChangesAsync();
        return new BookingResponse(booking.Id, car.Id, $"{car.Brand} {car.Model}", booking.StartDate, booking.EndDate, booking.TotalPrice, booking.Status);
    }

    public async Task CancelAsync(int id, int userId, bool isAdmin)
    {
        var booking = await bookings.GetByIdAsync(id) ?? throw new KeyNotFoundException("Booking not found.");
        if (!isAdmin && booking.CustomerAccountId != userId) throw new UnauthorizedAccessException("You cannot cancel this booking.");
        if (booking.Status is BookingStatus.Active or BookingStatus.Completed) throw new InvalidOperationException("This booking cannot be cancelled.");
        booking.Status=BookingStatus.Cancelled; await bookings.SaveChangesAsync();
    }
}
