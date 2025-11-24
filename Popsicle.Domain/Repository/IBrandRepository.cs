using PopsicleFactoryAPI.Domain.Filters;
using PopsicleFactoryAPI.Domain.Models;

namespace PopsicleFactoryAPI.Domain.Repository
{
    public interface IBrandRepository
    {
        Task<Brand?> GetByIdAsync(Guid id, bool showDeleted, CancellationToken ct = default);
        Task<IList<Brand>> SearchAsync(string? name, string? country, int? year, bool showDeleted, CancellationToken ct = default);
        Task<(IList<Brand> Items, int TotalCount)> SearchPagedAsync(BrandFilter filter, int pageNumber, int pageSize, bool showDeleted, CancellationToken ct = default);
        Task<Brand> AddAsync(Brand brand, CancellationToken ct = default);
        Task<Brand?> ReplaceAsync(Guid id, Brand replacement, CancellationToken ct = default);
        Task<Brand?> UpdateAsync(Guid id, Action<Brand> mutator, CancellationToken ct = default);
        Task<bool> DeleteAsync(Guid id, CancellationToken ct = default);
        Task<bool> HardDeleteAsync(Guid id, CancellationToken ct = default);
    }
}
