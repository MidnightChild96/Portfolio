using PopsicleFactoryAPI.Domain.Filters;
using PopsicleFactoryAPI.Domain.Models;

namespace PopsicleFactoryAPI.Domain.Repository;

public interface IPopsicleRepository
{
    Task<Popsicle?> GetByIdAsync(Guid id, bool showDeleted, CancellationToken ct = default);
    Task<Popsicle?> GetByTypeAsync(string type, bool showDeleted, CancellationToken ct = default);

    Task<IList<Popsicle>> SearchAsync(
        string? type, string? flavor, bool? isSeasonal, bool showDeleted, CancellationToken ct = default);
    Task<(IList<Popsicle> Items, int TotalCount)> SearchPagedAsync(
        PopsicleFilter filter, int pageNumber, int pageSize, bool showDeleted, CancellationToken ct = default);

    Task<Popsicle> AddAsync(Popsicle popsicle, CancellationToken ct = default);
    Task<Popsicle?> ReplaceAsync(Guid id, Popsicle replacement, CancellationToken ct = default);
    Task<Popsicle?> UpdateAsync(Guid id, Action<Popsicle> mutator, CancellationToken ct = default);

    Task<bool> DeleteAsync(Guid id, CancellationToken ct = default);
    Task<(IList<Guid> DeletedIds, IList<Guid> NotFoundIds)> BulkDeleteAsync(IEnumerable<Guid> ids, CancellationToken ct = default);

    Task<bool> HardDeleteAsync(Guid id, CancellationToken ct = default);
    Task<(IList<Guid> DeletedIds, IList<Guid> NotFoundIds)> BulkHardDeleteAsync(IEnumerable<Guid> ids, CancellationToken ct = default);

    Task<IList<Popsicle>> BulkAddAsync(IEnumerable<Popsicle> popsicles, CancellationToken ct = default);
    Task<(IList<Popsicle> Updated, IList<Guid> NotFoundIds)> BulkUpdateAsync(
        IEnumerable<(Guid Id, Action<Popsicle> Mutator)> updates, CancellationToken ct = default);
}
