using Carentix.Application.DTOs;
using Carentix.Application.Interfaces;
using Carentix.Domain.Entities;

namespace Carentix.Application.Services;

public sealed class LocationService(ILocationRepository repository) : ILocationService
{
    public Task<PageResult<RentalBranch>> GetAsync(int page,int pageSize) => repository.GetPageAsync(page,pageSize);
}

public sealed class CategoryService(ICategoryRepository repository) : ICategoryService
{
    public Task<IReadOnlyList<VehicleCategory>> GetAllAsync() => repository.GetAllAsync();
}

public sealed class UserService(IUserReadRepository repository) : IUserService
{
    public Task<PageResult<CustomerAccount>> GetAsync(int page,int pageSize) => repository.GetPageAsync(page,pageSize);
}
