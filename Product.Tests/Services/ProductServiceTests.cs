using Product.Manager.DTOs;
using Product.Manager.Exceptions;
using Product.Manager.Interface;
using Product.Manager.Service;
using ProductEntity = Product.Domain.Product;
using Xunit;

namespace Product.Tests.Services
{
    public class ProductServiceTests
    {
        [Fact]
        public async Task AddAsync_ShouldCreateActiveProductAndReturnId()
        {
            var repository = new FakeProductRepository();
            var service = new ProductService(repository);

            var result = await service.AddAsync(new ProductRequest
            {
                Name = "Notebook",
                Price = 3500.50m
            }, CancellationToken.None);

            Assert.Equal(1, result);
            Assert.NotNull(repository.LastAddedProduct);
            Assert.True(repository.LastAddedProduct!.IsActive);
            Assert.Equal("Notebook", repository.LastAddedProduct.Name);
        }

        [Fact]
        public async Task GetByIdAsync_WhenProductDoesNotExist_ShouldThrowNotFound()
        {
            var repository = new FakeProductRepository();
            var service = new ProductService(repository);

            await Assert.ThrowsAsync<NotFoundException>(() => service.GetByIdAsync(42, CancellationToken.None));
        }

        [Fact]
        public async Task UpdateAsync_WhenProductExists_ShouldReturnMappedResponse()
        {
            var repository = new FakeProductRepository();
            repository.Seed(new ProductEntity
            {
                Id = 7,
                Name = "Monitor",
                Price = 1000m,
                IsActive = true
            });

            var service = new ProductService(repository);

            var result = await service.UpdateAsync(7, new ProductRequest
            {
                Name = "Monitor 4K",
                Price = 1500m
            }, CancellationToken.None);

            Assert.Equal(7, result.Id);
            Assert.Equal("Monitor 4K", result.Name);
            Assert.Equal(1500m, result.Price);
        }

        private sealed class FakeProductRepository : IProductRepository
        {
            private readonly List<ProductEntity> _products = [];
            private int _nextId = 1;

            public ProductEntity? LastAddedProduct { get; private set; }

            public Task<int> AddAsync(ProductEntity product, CancellationToken cancellationToken = default)
            {
                product.Id = _nextId++;
                _products.Add(product);
                LastAddedProduct = product;
                return Task.FromResult(product.Id);
            }

            public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
            {
                var product = _products.FirstOrDefault(p => p.Id == id && p.IsActive);
                if (product is null)
                {
                    return Task.FromResult(false);
                }

                product.IsActive = false;
                return Task.FromResult(true);
            }

            public Task<IEnumerable<ProductEntity>> GetAllAsync(CancellationToken cancellationToken = default)
            {
                return Task.FromResult(_products.Where(p => p.IsActive).AsEnumerable());
            }

            public Task<ProductEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
            {
                return Task.FromResult(_products.FirstOrDefault(p => p.Id == id && p.IsActive));
            }

            public void Seed(ProductEntity product)
            {
                _products.Add(product);
                _nextId = Math.Max(_nextId, product.Id + 1);
            }

            public Task<ProductEntity?> UpdateAsync(ProductEntity product, CancellationToken cancellationToken = default)
            {
                var existing = _products.FirstOrDefault(p => p.Id == product.Id && p.IsActive);
                if (existing is null)
                {
                    return Task.FromResult<ProductEntity?>(null);
                }

                existing.Name = product.Name;
                existing.Price = product.Price;
                return Task.FromResult<ProductEntity?>(existing);
            }
        }
    }
}
