using AutoMapper;
using FluentValidation;
using MediatR;
using p48_lessons_asp.Data;
using p48_lessons_asp.Data.Entity;
using p48_lessons_asp.DTO.Product;
using p48_lessons_asp.Extensions;
using p48_lessons_asp.Models;
using p48_lessons_asp.Models.ProductRequestModels;
using p48_lessons_asp.Services.Slug;

namespace p48_lessons_asp.Features.Products.Commands.CreateProduct;

public class CreateProductHandler : IRequestHandler<CreateProductCommand, ResponseModel<object>>
{
    private readonly DataContext _dataContext;
    private readonly IValidator<CreateProductModel> _validator;
    private readonly ISlugService _slugService;
    private readonly IMapper _mapper;

    public CreateProductHandler(
        DataContext dataContext,
        IValidator<CreateProductModel> validator,
        ISlugService slugService,
        IMapper mapper)
    {
        _dataContext = dataContext;
        _validator = validator;
        _slugService = slugService;
        _mapper = mapper;
    }

    public async Task<ResponseModel<object>> Handle(
        CreateProductCommand request,
        CancellationToken cancellationToken)
    {
        var validationResult = await _validator.ValidateAsync(request.Model, cancellationToken);

        if (!validationResult.IsValid)
        {
            return new ResponseModel<object>
            {
                StatusCode = StatusCodes.Status400BadRequest,
                Message = "Validation error",
                Data = validationResult.Errors.Select(error => new
                {
                    propertyName = error.PropertyName,
                    errorMessage = error.ErrorMessage
                }).ToList()
            };
        }

        var product = new Product
        {
            Name = request.Model.Name,
            Slug = _slugService.GetSlug(request.Model.Name),
            CategoryId = request.Model.CategoryId,
            Price = request.Model.Price,
            Description = request.Model.Description
        };

        try
        {
            await _dataContext.Products.AddAsync(product, cancellationToken);
            await _dataContext.SaveChangesAsync(cancellationToken);

            return new ResponseModel<object>
            {
                StatusCode = StatusCodes.Status201Created,
                Message = "Created",
                Data = _mapper.Map<ProductDto>(product)
            };
        }
        catch (OperationCanceledException)
        {
            return new ResponseModel<object>
            {
                StatusCode = StatusCodes.Status503ServiceUnavailable,
                Message = "Service is unavailable"
            };
        }
    }
}
