using PopsicleFactoryAPI.Application.ViewModels;
using PopsicleFactoryAPI.Application.DTOs;
using PopsicleFactoryAPI.Application.Factories;
using PopsicleFactoryAPI.Application.Mapping;
using PopsicleFactoryAPI.Domain.Filters;
using PopsicleFactoryAPI.Domain.Repository;
using PopsicleFactoryAPI.Domain.Models;

namespace PopsicleFactoryAPI.Application.Services;

public sealed class PopsicleAppService(IPopsicleRepository repo, IPopsicleFactory factory) : IPopsicleAppService
{
    private readonly IPopsicleRepository _repo = repo;
    private readonly IPopsicleFactory _factory = factory;

    public async Task<PopsicleViewModel?> GetByIdAsync(Guid id, bool showDeleted = false, CancellationToken ct = default)
    {
        var popsicle = await _repo.GetByIdAsync(id, showDeleted, ct);

        return popsicle != null ? PopsicleMapper.ToViewModel(popsicle) : null; 
    }

    public async Task<PopsicleViewModel?> GetByTypeAsync(string type, bool showDeleted = false, CancellationToken ct = default)
    {
        var popsicle = await _repo.GetByTypeAsync(type, showDeleted, ct);

        return popsicle != null ? PopsicleMapper.ToViewModel(popsicle) : null;
    }

    public async Task<IList<PopsicleViewModel>> SearchAsync(
        string? typeContains,
        string? flavorContains, bool? isSeasonal,
        bool showDeleted = false,
        CancellationToken ct = default)
    {
        return PopsicleMapper.ToViewModels(await _repo.SearchAsync(typeContains, flavorContains, isSeasonal, showDeleted, ct));
    }

    public async Task<(IList<PopsicleViewModel> Items, int TotalCount)> SearchPagedAsync(
        PopsicleFilter filter, 
        int pageNumber, 
        int pageSize, 
        bool showDeleted = false,
        CancellationToken ct = default)
    {
        var (items, total) = await _repo.SearchPagedAsync(filter, pageNumber, pageSize, showDeleted, ct);

        return (PopsicleMapper.ToViewModels(items), total);
    }

    public async Task<PopsicleViewModel> CreateAsync(CreatePopsicleRequest request, CancellationToken ct = default)
    {
        var createdPopsicle = _factory.Create(request.Type, request.Name, request.Flavor, request.Calories, request.IsSeasonal, request.Price);
        var addedPopsicle = await _repo.AddAsync(createdPopsicle, ct);

        return PopsicleMapper.ToViewModel(addedPopsicle);
    }

    public async Task<PopsicleViewModel?> ReplaceAsync(Guid id, ReplacePopsicleRequest request, CancellationToken ct = default)
    {
        var updated = await _repo.UpdateAsync(id, pops =>
        {
            pops.Replace(request.Type.Trim(),
                      request.Name.Trim(),
                      request.Flavor.Trim(),
                      request.Calories,
                      request.IsSeasonal,
                      request.Price);
        }, ct);

        return updated == null ? null : PopsicleMapper.ToViewModel(updated);
    }

    public async Task<PopsicleViewModel?> UpdateAsync(Guid id, UpdatePopsicleRequest request, CancellationToken ct = default)
    {
        var updated = await _repo.UpdateAsync(id, pops =>
        {
            pops.Update(request.Type?.Trim(),
                     request.Name?.Trim(),
                     request.Flavor?.Trim(),
                     request.Calories,
                     request.IsSeasonal,
                     request.Price);
        }, ct);

        return updated is null ? null : PopsicleMapper.ToViewModel(updated);
    }

    public Task<bool> SoftDeleteAsync(Guid id, CancellationToken ct = default)
    {
        return _repo.DeleteAsync(id, ct);
    }
    public Task<bool> HardDeleteAsync(Guid id, CancellationToken ct = default)
    {
        return _repo.HardDeleteAsync(id, ct);
    }

    public async Task<IList<PopsicleViewModel>> BulkCreateAsync(BulkCreatePopsiclesRequest request, CancellationToken ct = default)
    {
        var popsicles = request.Items.Select(
            req => _factory.Create(req.Type, req.Name, req.Flavor, req.Calories, req.IsSeasonal, req.Price)).ToList();

        var created = await _repo.BulkAddAsync(popsicles, ct);
        return PopsicleMapper.ToViewModels(created);
    }

    #region Bulk Methods

    public async Task<(IList<PopsicleViewModel> Updated, IList<Guid> NotFoundIds)> BulkUpdateAsync(
        BulkUpdatePopsiclesRequest request,
        CancellationToken ct = default)
    {
        var updates = request.Items
            .GroupBy(i => i.Id)
            .Select(g => g.First())
            .Select(i => (i.Id, Mutator: new Action<Popsicle>(pops =>
            {
                pops.Update(i.Type?.Trim(),
                         i.Name?.Trim(),
                         i.Flavor?.Trim(),
                         i.Calories,
                         i.IsSeasonal,
                         i.Price);
            })));

        var (updated, notFound) = await _repo.BulkUpdateAsync(updates, ct);
        return (PopsicleMapper.ToViewModels(updated), notFound);
    }

    public Task<(IList<Guid> DeletedIds, IList<Guid> NotFoundIds)> BulkSoftDeleteAsync(
        BulkDeletePopsiclesRequest request,
        CancellationToken ct = default)
    {
        return _repo.BulkDeleteAsync(request.Ids, ct);
    }

    public Task<(IList<Guid> DeletedIds, IList<Guid> NotFoundIds)> BulkHardDeleteAsync(
        BulkDeletePopsiclesRequest request,
        CancellationToken ct = default)
    {
        return _repo.BulkHardDeleteAsync(request.Ids, ct);
    }
    #endregion
}