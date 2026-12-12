using Carentix.Application.DTOs;
using Carentix.Domain.Entities;
using Carentix.Domain.Enums;

namespace Carentix.Application.Interfaces;

public interface IUserRepository { Task<CustomerAccount?> GetByEmailAsync(string email); Task<CustomerAccount?> GetByIdAsync(int id); Task AddAsync(CustomerAccount user); Task SaveChangesAsync(); }
public interface ICarRepository { Task<PageResult<RentalVehicle>> GetPageAsync(int page,int pageSize,string? search,int? categoryId,decimal? minPrice,decimal? maxPrice,string? fuelType,string? transmission); Task<RentalVehicle?> GetByIdAsync(int id); Task AddAsync(RentalVehicle car); void Remove(RentalVehicle car); Task SaveChangesAsync(); }
public interface IBookingRepository { Task<PageResult<RentalOrder>> GetPageAsync(int page,int pageSize,int? userId,bool isAdmin,BookingStatus? status,DateTime? from,DateTime? to); Task<RentalOrder?> GetByIdAsync(int id); Task AddAsync(RentalOrder booking); Task<bool> HasOverlapAsync(int carId,DateTime start,DateTime end); Task SaveChangesAsync(); }
public interface IPaymentRepository { Task AddAsync(PaymentRecord payment); }
public interface IReviewRepository { Task AddAsync(VehicleReview review); }
public interface ILocationRepository { Task<bool> ExistsAsync(int id); Task<PageResult<RentalBranch>> GetPageAsync(int page,int pageSize); }
public interface IUserReadRepository { Task<PageResult<CustomerAccount>> GetPageAsync(int page,int pageSize); }
public interface ICategoryRepository { Task<IReadOnlyList<VehicleCategory>> GetAllAsync(); }
public interface IUserService { Task<PageResult<CustomerAccount>> GetAsync(int page,int pageSize); }
public interface ILocationService { Task<PageResult<RentalBranch>> GetAsync(int page,int pageSize); }
public interface ICategoryService { Task<IReadOnlyList<VehicleCategory>> GetAllAsync(); }
public interface IAuthService { Task<AuthResponse> RegisterAsync(RegisterRequest request); Task<AuthResponse> LoginAsync(LoginRequest request); Task ConfirmEmailAsync(string email,string token); Task RequestPasswordResetAsync(string email); Task ResetPasswordAsync(string email,string token,string newPassword); }
public interface ICarService { Task<PageResult<RentalVehicle>> GetAsync(int page,int pageSize,string? search,int? categoryId,decimal? minPrice,decimal? maxPrice,string? fuelType,string? transmission); Task<RentalVehicle> GetByIdAsync(int id); Task<int> CreateAsync(CreateCarRequest request); Task UpdateAsync(int id,UpdateCarRequest request); Task DeleteAsync(int id); }
public interface IBookingService { Task<PageResult<BookingResponse>> GetAsync(int page,int pageSize,int? userId,bool isAdmin,BookingStatus? status,DateTime? from,DateTime? to); Task<BookingResponse> CreateAsync(int userId,CreateBookingRequest request); Task CancelAsync(int id,int userId,bool isAdmin); }
public interface IEmailService { Task SendAsync(string to,string subject,string html); }
public interface ITokenService { AuthResponse Create(CustomerAccount user); }
public interface IPasswordService { string Hash(string password); bool Verify(string password,string hash); }
