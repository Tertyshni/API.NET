using MediatR;
using p48_lessons_asp.Models;
using p48_lessons_asp.Models.ProductRequestModels;

namespace p48_lessons_asp.Features.Products.Commands.CreateProductImage;

public class CreateProductImageCommand : IRequest<ResponseModel<object>>
{
    public CreateProductImageRequest Model { get; }

    public CreateProductImageCommand(CreateProductImageRequest model)
    {
        Model = model;
    }
}
