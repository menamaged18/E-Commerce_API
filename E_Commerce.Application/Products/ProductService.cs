using AutoMapper;
using E_Commerce.Application.DTOs;
using E_Commerce.Domain.Common;
using E_Commerce.Domain.Interfaces;
using E_Commerce.Domain.Products;

namespace E_Commerce.Application.Products;

public class ProductService : IProductService
{
    private readonly IGenericRepository<Product> _productRepository;
    private readonly IGenericRepository<ProductBrand> _brandRepository;
    private readonly IGenericRepository<ProductType> _typeRepository;
    private readonly IMapper _mapper;

    public ProductService(
        IGenericRepository<Product> productRepository,
        IGenericRepository<ProductBrand> brandRepository,
        IGenericRepository<ProductType> typeRepository,
        IMapper mapper)
    {
        _productRepository = productRepository;
        _brandRepository = brandRepository;
        _typeRepository = typeRepository;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<ProductDto>> GetAllProductsAsync()
    {
        // Address navigation property issue by using .Include() for Brand and Type
        var products = await _productRepository.GetAllWithIncludeAsync(p => p.Brand, p => p.Type);
        return _mapper.Map<IReadOnlyList<ProductDto>>(products);
    }

    public async Task<ProductDto?> GetProductByIdAsync(int id)
    {
        var products = await _productRepository.GetAllWithIncludeAsync(p => p.Brand, p => p.Type);
        var product = products.FirstOrDefault(p => p.Id == id);
        return product is null ? null : _mapper.Map<ProductDto>(product);
    }

    public async Task<IReadOnlyList<BrandDto>> GetAllBrandsAsync()
    {
        var brands = await _brandRepository.GetAllAsync();
        return _mapper.Map<IReadOnlyList<BrandDto>>(brands);
    }

    public async Task<IReadOnlyList<TypeDto>> GetAllTypesAsync()
    {
        var types = await _typeRepository.GetAllAsync();
        return _mapper.Map<IReadOnlyList<TypeDto>>(types);
    }
}