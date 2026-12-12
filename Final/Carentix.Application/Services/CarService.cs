using Carentix.Application.DTOs;
using Carentix.Application.Interfaces;
using Carentix.Domain.Entities;

namespace Carentix.Application.Services;

public sealed class CarService(ICarRepository cars) : ICarService
{
    public Task<PageResult<RentalVehicle>> GetAsync(int page, int pageSize, string? search, int? categoryId, decimal? minPrice, decimal? maxPrice, string? fuelType, string? transmission)
        => cars.GetPageAsync(page, pageSize, search, categoryId, minPrice, maxPrice, fuelType, transmission);

    public async Task<RentalVehicle> GetByIdAsync(int id)
        => await cars.GetByIdAsync(id) ?? throw new KeyNotFoundException("Car not found.");

    public async Task<int> CreateAsync(CreateCarRequest request)
    {
        var car = new RentalVehicle { Brand=request.Brand, Model=request.Model, Year=request.Year, RegistrationNumber=request.RegistrationNumber, FuelType=request.FuelType, Transmission=request.Transmission, Seats=request.Seats, PricePerDay=request.PricePerDay, CategoryId=request.CategoryId, ImageUrl=request.ImageUrl };
        await cars.AddAsync(car); await cars.SaveChangesAsync(); return car.Id;
    }

    public async Task UpdateAsync(int id, UpdateCarRequest request)
    {
        var car = await GetByIdAsync(id);
        car.Brand=request.Brand; car.Model=request.Model; car.Year=request.Year; car.FuelType=request.FuelType; car.Transmission=request.Transmission; car.Seats=request.Seats; car.PricePerDay=request.PricePerDay; car.CategoryId=request.CategoryId; car.ImageUrl=request.ImageUrl; car.Status=request.Status;
        await cars.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id) { var car=await GetByIdAsync(id); cars.Remove(car); await cars.SaveChangesAsync(); }
}
