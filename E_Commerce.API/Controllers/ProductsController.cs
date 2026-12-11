using E_Commerce.Application.DTOs;
using E_Commerce.Application.Products;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    [OutputCache]
    public async Task<ActionResult<IReadOnlyList<ProductDto>>> GetProducts()
    {
        var products = await _productService.GetAllProductsAsync();
        return Ok(products);
    }

    [HttpGet("{id}")]
    [OutputCache]
    public async Task<ActionResult<ProductDto>> GetProduct(int id)
    {
        var product = await _productService.GetProductByIdAsync(id);
        return product is null ? NotFound() : Ok(product);
    }

    [HttpGet("brands")]
    [OutputCache]
    public async Task<ActionResult<IReadOnlyList<BrandDto>>> GetBrands()
    {
        var brands = await _productService.GetAllBrandsAsync();
        return Ok(brands);
    }

    [HttpGet("types")]
    [OutputCache]
    public async Task<ActionResult<IReadOnlyList<TypeDto>>> GetTypes()
    {
        var types = await _productService.GetAllTypesAsync();
        return Ok(types);
    }
}