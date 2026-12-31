using Microsoft.EntityFrameworkCore;
using Products.Application.Abstractions;
using Products.Domain.Entities;

namespace Products.Infrastructure.Persistence
{
    public class ProductRepository(ProductsDbContext db) : IProductRepository
    {
        public void Add(Product product) => db.Products.Add(product);

        public Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken) => db.Products.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        public Task<bool> ItemCodeExistsAsync(string itemCode, CancellationToken cancellationToken) => db.Products.AnyAsync(p => p.ItemCode == itemCode, cancellationToken);
    }
}
