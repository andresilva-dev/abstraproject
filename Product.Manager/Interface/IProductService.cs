using Product.Manager.DTOs;

namespace Product.Manager.Interface
{
    public interface IProductService
    {
        Task<int> AddAsync(ProductRequest product, CancellationToken cancellationToken = default);
        Task<IEnumerable<ProductResponse>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<ProductResponse> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
        Task<ProductResponse> UpdateAsync(int id, ProductRequest product, CancellationToken cancellationToken = default);
    }
}

