using Product.Manager.DTOs;
using Product.Manager.Exceptions;
using Product.Manager.Interface;

namespace Product.Manager.Service
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<int> AddAsync(ProductRequest product, CancellationToken cancellationToken = default)
        {
            Domain.Product newProduct = new()
            {
                Name = product.Name,
                IsActive = true,
                Price = product.Price
            };

            return await _productRepository.AddAsync(newProduct, cancellationToken);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var deleted = await _productRepository.DeleteAsync(id, cancellationToken);
            if (!deleted)
            {
                throw new NotFoundException($"Product with id '{id}' was not found.");
            }

            return true;
        }

        public async Task<IEnumerable<ProductResponse>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var products = await _productRepository.GetAllAsync(cancellationToken);
            return products.Select(p => new ProductResponse
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price
            });
        }

        public async Task<ProductResponse> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var product = await _productRepository.GetByIdAsync(id, cancellationToken);

            if (product is null)
            {
                throw new NotFoundException($"Product with id '{id}' was not found.");
            }

            return new ProductResponse
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price
            };
        }

        public async Task<ProductResponse> UpdateAsync(int id, ProductRequest product, CancellationToken cancellationToken = default)
        {
            Domain.Product updateProduct = new()
            {
                Id = id,
                Name = product.Name,
                Price = product.Price,
                IsActive = true
            };

            var savedProduct = await _productRepository.UpdateAsync(updateProduct, cancellationToken);
            if (savedProduct is null)
            {
                throw new NotFoundException($"Product with id '{id}' was not found.");
            }

            return new ProductResponse
            {
                Id = savedProduct.Id,
                Name = savedProduct.Name,
                Price = savedProduct.Price
            };
        }
    }
}

