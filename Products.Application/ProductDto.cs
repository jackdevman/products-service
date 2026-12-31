using Products.Domain.Entities;

namespace Products.Application
{
    public record ProductDto(int Id, string ItemCode, string Description, string Condition, decimal Price, decimal Cost, bool IsActive)
    {
        public static ProductDto From(Product product) => new(
            product.Id, product.ItemCode, product.Description, product.Condition,
            product.Price, product.Cost, product.IsActive);
    }
}
