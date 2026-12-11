using E_Commerce.Application.DTOs;

namespace E_Commerce.Application.Products;

public interface IProductService
{
    Task<IReadOnlyList<ProductDto>> GetAllProductsAsync();

    Task<ProductDto?> GetProductByIdAsync(int id);

    Task<IReadOnlyList<BrandDto>> GetAllBrandsAsync();

    Task<IReadOnlyList<TypeDto>> GetAllTypesAsync();
}