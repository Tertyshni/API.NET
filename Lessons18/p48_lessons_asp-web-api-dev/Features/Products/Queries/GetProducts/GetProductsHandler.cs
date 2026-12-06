using MediatR;
using Microsoft.EntityFrameworkCore;
using p48_lessons_asp.Data;
using p48_lessons_asp.Models;

namespace p48_lessons_asp.Features.Products.Queries.GetProducts;

public class GetProductsHandler : IRequestHandler<GetProductsQuery, ResponseModel<object>>
{
    private readonly DataContext _dataContext;

    public GetProductsHandler(DataContext dataContext)
    {
        _dataContext = dataContext;
    }

    public async Task<ResponseModel<object>> Handle(
        GetProductsQuery request,
        CancellationToken cancellationToken)
    {
        var products = await _dataContext.Products
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        if (products.Count == 0)
        {
            return new ResponseModel<object>
            {
                StatusCode = StatusCodes.Status404NotFound,
                Message = "Products not found"
            };
        }

        return new ResponseModel<object>
        {
            StatusCode = StatusCodes.Status200OK,
            Message = "Ok",
            Data = products
        };
    }
}
