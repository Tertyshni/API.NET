using MediatR;
using p48_lessons_asp.Models;

namespace p48_lessons_asp.Features.Products.Queries.GetProducts;

public class GetProductsQuery : IRequest<ResponseModel<object>>
{
}
