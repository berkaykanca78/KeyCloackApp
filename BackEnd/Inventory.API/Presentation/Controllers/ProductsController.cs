using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Inventory.API.Application.DTOs;
using Inventory.API.Application.Ports;
using Inventory.API.Domain.Aggregates;
using Shared.Api;

namespace Inventory.API.Presentation.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<ActionResult<ResultDto<IEnumerable<ProductDto>>>> GetAll(CancellationToken cancellationToken)
    {
        var list = await _productService.GetAllAsync(cancellationToken);
        var dtos = list.Select(p => new ProductDto(p.Id, p.Name.Value, p.ImageKey, p.UnitPrice, p.Currency));
        return Ok(ResultDto<IEnumerable<ProductDto>>.Success(dtos));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<ResultDto<ProductDto>>> Create([FromBody] CreateProductRequest request, CancellationToken cancellationToken)
    {
        var (product, error) = await _productService.CreateAsync(request, cancellationToken);
        if (error != null)
            return BadRequest(ResultDto<ProductDto>.Failure(error));
        if (product == null)
            return BadRequest(ResultDto<ProductDto>.Failure("Ürün eklenemedi."));
        var dto = new ProductDto(product.Id, product.Name.Value, product.ImageKey, product.UnitPrice, product.Currency);
        return Ok(ResultDto<ProductDto>.Success(dto, "Ürün eklendi."));
    }

    /// <summary>Ürün için dönemsel indirim tanımlar.</summary>
    [Authorize(Roles = "Admin")]
    [HttpPost("discounts")]
    public async Task<ActionResult<ResultDto<ProductDiscount>>> CreateDiscount([FromBody] CreateProductDiscountRequest request, CancellationToken cancellationToken = default)
    {
        var (discount, error, isNotFound) = await _productService.CreateDiscountAsync(request, cancellationToken);
        if (error != null)
            return isNotFound ? NotFound(ResultDto<ProductDiscount>.Failure(error)) : BadRequest(ResultDto<ProductDiscount>.Failure(error));
        if (discount == null)
            return BadRequest(ResultDto<ProductDiscount>.Failure("İndirim eklenemedi."));
        return Ok(ResultDto<ProductDiscount>.Success(discount, "İndirim eklendi."));
    }
}
