using AutoMapper;
using E_Commerce.Application.DTOs;
using E_Commerce.Domain.Orders;
using E_Commerce.Domain.Products;

namespace E_Commerce.Application.MappingProfiles;

public class ProductMappingProfile : Profile
{
    public ProductMappingProfile()
    {
        CreateMap<Product, ProductDto>()
            .ForMember(d => d.Brand, o => o.MapFrom(s => s.Brand.Name))
            .ForMember(d => d.Type, o => o.MapFrom(s => s.Type.Name));

        CreateMap<ProductBrand, BrandDto>();
        CreateMap<ProductType, TypeDto>();

        CreateMap<Order, OrderDto>()
            .ForMember(d => d.BuyerEmail, o => o.MapFrom(s => s.UserEmail));

        CreateMap<OrderItem, OrderItemDto>();
        CreateMap<DeliveryMethod, DeliveryMethodDto>();
        CreateMap<OrderAddress, OrderAddressDto>();
    }
}