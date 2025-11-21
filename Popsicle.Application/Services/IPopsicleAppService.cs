using PopsicleFactoryAPI.Application.DTOs;
using PopsicleFactoryAPI.Application.ViewModels;
using PopsicleFactoryAPI.Domain.Filters;

namespace PopsicleFactoryAPI.Application.Services;

public interface IPopsicleAppService
{
    Task<PopsicleViewModel?> GetByIdAsync(Guid id, bool showDeleted, CancellationToken ct = default);
    Task<PopsicleViewModel?> GetByTypeAsync(string type, bool showDeleted, CancellationToken ct = default);
    Task<IList<PopsicleViewModel>> SearchAsync(
        string? typeContains, string? flavorContains, bool? isSeasonal, bool showDeleted, CancellationToken ct = default);

    Task<(IList<PopsicleViewModel> Items, int TotalCount)> SearchPagedAsync(
        PopsicleFilter filter, int pageNumber, int pageSize, bool showDeleted,CancellationToken ct = default);

    Task<PopsicleViewModel> CreateAsync(CreatePopsicleRequest request, CancellationToken ct = default);
    Task<PopsicleViewModel?> ReplaceAsync(Guid id, ReplacePopsicleRequest request, CancellationToken ct = default);
    Task<PopsicleViewModel?> UpdateAsync(Guid id, UpdatePopsicleRequest request, CancellationToken ct = default);
    Task<bool> SoftDeleteAsync(Guid id, CancellationToken ct = default);
    Task<bool> HardDeleteAsync(Guid id, CancellationToken ct = default);
    Task<IList<PopsicleViewModel>> BulkCreateAsync(BulkCreatePopsiclesRequest request, CancellationToken ct = default);
    Task<(IList<PopsicleViewModel> Updated, IList<Guid> NotFoundIds)> BulkUpdateAsync(
        BulkUpdatePopsiclesRequest request, CancellationToken ct = default);

    Task<(IList<Guid> DeletedIds, IList<Guid> NotFoundIds)> BulkSoftDeleteAsync(
        BulkDeletePopsiclesRequest request, CancellationToken ct = default);

    Task<(IList<Guid> DeletedIds, IList<Guid> NotFoundIds)> BulkHardDeleteAsync(
        BulkDeletePopsiclesRequest request, CancellationToken ct = default);
}