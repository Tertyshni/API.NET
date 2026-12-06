using AutoMapper;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using p48_lessons_asp.Data;
using p48_lessons_asp.Data.Entity;
using p48_lessons_asp.DTO.Product;
using p48_lessons_asp.Models;
using p48_lessons_asp.Models.ProductRequestModels;
using p48_lessons_asp.Services.StorageService;

namespace p48_lessons_asp.Features.Products.Commands.CreateProductImage;

public class CreateProductImageHandler : IRequestHandler<CreateProductImageCommand, ResponseModel<object>>
{
    private readonly DataContext _dataContext;
    private readonly IValidator<CreateProductImageRequest> _validator;
    private readonly IStorageService _storageService;
    private readonly IMapper _mapper;

    public CreateProductImageHandler(
        DataContext dataContext,
        IValidator<CreateProductImageRequest> validator,
        IStorageService storageService,
        IMapper mapper)
    {
        _dataContext = dataContext;
        _validator = validator;
        _storageService = storageService;
        _mapper = mapper;
    }

    public async Task<ResponseModel<object>> Handle(
        CreateProductImageCommand request,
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

        var product = await _dataContext.Products
            .FirstOrDefaultAsync(p => p.Id == request.Model.ProductId, cancellationToken);

        if (product == null)
        {
            return new ResponseModel<object>
            {
                StatusCode = StatusCodes.Status404NotFound,
                Message = "Product not found"
            };
        }

        var imageUrl = await _storageService.SaveFileAsync(
            nameof(Product),
            product.Name,
            request.Model.Image);

        if (string.IsNullOrEmpty(imageUrl))
        {
            return new ResponseModel<object>
            {
                StatusCode = StatusCodes.Status503ServiceUnavailable,
                Message = "Product image not added"
            };
        }

        var productImage = new ProductImage
        {
            Url = imageUrl,
            ProductId = product.Id,
            Order = 0
        };

        await _dataContext.ProductImages.AddAsync(productImage, cancellationToken);
        await _dataContext.SaveChangesAsync(cancellationToken);

        return new ResponseModel<object>
        {
            StatusCode = StatusCodes.Status201Created,
            Message = "Created",
            Data = _mapper.Map<ProductImageDto>(productImage)
        };
    }
}
