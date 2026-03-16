using Microsoft.EntityFrameworkCore;
using Product.Manager.Interface;
using Product.Access.Context;

namespace Product.Access.Repository
{
    public class ProductRepository : IProductRepository
    {
        private readonly ProductDbContext _productDbContext;

        public ProductRepository(ProductDbContext context)
        {
            _productDbContext = context;
        }

        public async Task<int> AddAsync(Domain.Product product, CancellationToken cancellationToken = default)
        {
            await _productDbContext.Products.AddAsync(product, cancellationToken);
            await _productDbContext.SaveChangesAsync(cancellationToken);
            return product.Id;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var productToDelete = await _productDbContext.Products
                .FirstOrDefaultAsync(x => x.IsActive && x.Id == id, cancellationToken);

            if (productToDelete is null)
            {
                return false;
            }

            productToDelete.IsActive = false;
            await _productDbContext.SaveChangesAsync(cancellationToken);

            return true;
        }

        public async Task<IEnumerable<Domain.Product>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _productDbContext.Products
                .Where(x => x.IsActive)
                .ToListAsync(cancellationToken);
        }

        public async Task<Domain.Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _productDbContext.Products
                .FirstOrDefaultAsync(x => x.IsActive && x.Id == id, cancellationToken);
        }

        public async Task<Domain.Product?> UpdateAsync(Domain.Product product, CancellationToken cancellationToken = default)
        {
            var existingProduct = await _productDbContext.Products
                .FirstOrDefaultAsync(x => x.IsActive && x.Id == product.Id, cancellationToken);

            if (existingProduct is null)
            {
                return null;
            }

            existingProduct.Name = product.Name;
            existingProduct.Price = product.Price;

            await _productDbContext.SaveChangesAsync(cancellationToken);

            return existingProduct;
        }
    }
}

