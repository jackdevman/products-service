using Products.Domain.Entities;

namespace Products.Application.Abstractions
{
    public interface IProductRepository
    {
        Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken);
        Task<bool> ItemCodeExistsAsync(string itemCode, CancellationToken cancellationToken);
        void Add(Product product);
    }
}
