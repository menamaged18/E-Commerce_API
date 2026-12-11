using E_Commerce.Domain.Common;

namespace E_Commerce.Domain.Products;

public class ProductType : BaseEntity
{
    public string Name { get; set; } = string.Empty;
}
