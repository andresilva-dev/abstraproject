namespace Product.Manager.Interface
{
    public interface IProductRepository
    {
        Task<int> AddAsync(Domain.Product product, CancellationToken cancellationToken = default);
        Task<IEnumerable<Domain.Product>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<Domain.Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
        Task<Domain.Product?> UpdateAsync(Domain.Product product, CancellationToken cancellationToken = default);
    }
}

