using MediatR;
using p48_lessons_asp.Models;
using p48_lessons_asp.Models.ProductRequestModels;

namespace p48_lessons_asp.Features.Products.Commands.CreateProduct;

public class CreateProductCommand : IRequest<ResponseModel<object>>
{
    public CreateProductModel Model { get; }

    public CreateProductCommand(CreateProductModel model)
    {
        Model = model;
    }
}
