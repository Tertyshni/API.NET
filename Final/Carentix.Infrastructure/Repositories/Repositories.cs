using Carentix.Application.DTOs;
using Carentix.Application.Interfaces;
using Carentix.Domain.Entities;
using Carentix.Domain.Enums;
using Carentix.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Carentix.Infrastructure.Repositories;

public sealed class UserRepository(CarentixDbContext db) : IUserRepository
{
    public Task<CustomerAccount?> GetByEmailAsync(string email) => db.Users.SingleOrDefaultAsync(x=>x.Email==email);
    public Task<CustomerAccount?> GetByIdAsync(int id) => db.Users.FindAsync(id).AsTask();
    public async Task AddAsync(CustomerAccount user) => await db.Users.AddAsync(user);
    public Task SaveChangesAsync() => db.SaveChangesAsync();
}

public sealed class UserReadRepository(CarentixDbContext db) : IUserReadRepository
{
    public async Task<PageResult<CustomerAccount>> GetPageAsync(int page,int pageSize)
    {
        page=Math.Max(1,page); pageSize=Math.Clamp(pageSize,1,100);
        var query=db.Users.AsNoTracking().OrderByDescending(x=>x.CreatedAt);
        var total=await query.CountAsync();
        var items=await query.Skip((page-1)*pageSize).Take(pageSize).ToListAsync();
        return new PageResult<CustomerAccount>(items,page,pageSize,total);
    }
}

public sealed class CarRepository(CarentixDbContext db) : ICarRepository
{
    public async Task<PageResult<RentalVehicle>> GetPageAsync(int page,int pageSize,string? search,int? categoryId,decimal? minPrice,decimal? maxPrice,string? fuelType,string? transmission)
    {
        page=Math.Max(1,page); pageSize=Math.Clamp(pageSize,1,100);
        var query=db.Cars.AsNoTracking().Include(x=>x.Category).AsQueryable();
        if(!string.IsNullOrWhiteSpace(search)) query=query.Where(x=>(x.Brand+" "+x.Model).Contains(search));
        if(categoryId.HasValue) query=query.Where(x=>x.CategoryId==categoryId.Value);
        if(minPrice.HasValue) query=query.Where(x=>x.PricePerDay>=minPrice.Value);
        if(maxPrice.HasValue) query=query.Where(x=>x.PricePerDay<=maxPrice.Value);
        if(!string.IsNullOrWhiteSpace(fuelType)) query=query.Where(x=>x.FuelType==fuelType);
        if(!string.IsNullOrWhiteSpace(transmission)) query=query.Where(x=>x.Transmission==transmission);
        var total=await query.CountAsync();
        var items=await query.OrderBy(x=>x.Brand).ThenBy(x=>x.Model).Skip((page-1)*pageSize).Take(pageSize).ToListAsync();
        return new PageResult<RentalVehicle>(items,page,pageSize,total);
    }
    public Task<RentalVehicle?> GetByIdAsync(int id) => db.Cars.Include(x=>x.Category).FirstOrDefaultAsync(x=>x.Id==id);
    public async Task AddAsync(RentalVehicle car) => await db.Cars.AddAsync(car);
    public void Remove(RentalVehicle car) => db.Cars.Remove(car);
    public Task SaveChangesAsync() => db.SaveChangesAsync();
}

public sealed class BookingRepository(CarentixDbContext db) : IBookingRepository
{
    public async Task<PageResult<RentalOrder>> GetPageAsync(int page,int pageSize,int? userId,bool isAdmin,BookingStatus? status,DateTime? from,DateTime? to)
    {
        page=Math.Max(1,page); pageSize=Math.Clamp(pageSize,1,100);
        var query=db.Bookings.AsNoTracking().Include(x=>x.Vehicle).AsQueryable();
        if(!isAdmin || userId.HasValue) query=query.Where(x=>x.CustomerAccountId==userId);
        if(status.HasValue) query=query.Where(x=>x.Status==status.Value);
        if(from.HasValue) query=query.Where(x=>x.StartDate>=from.Value);
        if(to.HasValue) query=query.Where(x=>x.EndDate<=to.Value);
        var total=await query.CountAsync();
        var items=await query.OrderByDescending(x=>x.CreatedAt).Skip((page-1)*pageSize).Take(pageSize).ToListAsync();
        return new PageResult<RentalOrder>(items,page,pageSize,total);
    }
    public Task<RentalOrder?> GetByIdAsync(int id) => db.Bookings.Include(x=>x.Vehicle).FirstOrDefaultAsync(x=>x.Id==id);
    public async Task AddAsync(RentalOrder booking) => await db.Bookings.AddAsync(booking);
    public Task<bool> HasOverlapAsync(int carId,DateTime start,DateTime end) => db.Bookings.AnyAsync(x=>x.RentalVehicleId==carId&&x.Status!=BookingStatus.Cancelled&&x.Status!=BookingStatus.Completed&&start<x.EndDate&&end>x.StartDate);
    public Task SaveChangesAsync() => db.SaveChangesAsync();
}

public sealed class PaymentRepository(CarentixDbContext db) : IPaymentRepository { public async Task AddAsync(PaymentRecord payment) => await db.Payments.AddAsync(payment); }
public sealed class ReviewRepository(CarentixDbContext db) : IReviewRepository { public async Task AddAsync(VehicleReview review) => await db.Reviews.AddAsync(review); }
public sealed class LocationRepository(CarentixDbContext db) : ILocationRepository
{
    public Task<bool> ExistsAsync(int id) => db.Locations.AnyAsync(x=>x.Id==id);
    public async Task<PageResult<RentalBranch>> GetPageAsync(int page,int pageSize)
    {
        page=Math.Max(1,page); pageSize=Math.Clamp(pageSize,1,100); var query=db.Locations.AsNoTracking().OrderBy(x=>x.City).ThenBy(x=>x.Name); var total=await query.CountAsync(); var items=await query.Skip((page-1)*pageSize).Take(pageSize).ToListAsync(); return new PageResult<RentalBranch>(items,page,pageSize,total);
    }
}
public sealed class CategoryRepository(CarentixDbContext db) : ICategoryRepository { public async Task<IReadOnlyList<VehicleCategory>> GetAllAsync() => await db.Categories.AsNoTracking().OrderBy(x=>x.Name).ToListAsync(); }
