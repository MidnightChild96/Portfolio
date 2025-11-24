using PopsicleFactoryAPI.Application.DTOs;
using PopsicleFactoryAPI.Application.Factories;
using PopsicleFactoryAPI.Application.Mapping;
using PopsicleFactoryAPI.Application.ViewModels;
using PopsicleFactoryAPI.Domain.Filters;
using PopsicleFactoryAPI.Domain.Repository;
using PopsicleFactoryAPI.Domain.Models;

namespace PopsicleFactoryAPI.Application.Services;

public class BrandAppService(IBrandRepository repo, IBrandFactory factory) : IBrandAppService
{
    private readonly IBrandRepository _repo = repo;
    private readonly IBrandFactory _factory = factory;

    public async Task<BrandViewModel?> GetByIdAsync(Guid id, bool showDeleted = false, CancellationToken ct = default)
    {
        var brand = await _repo.GetByIdAsync(id, showDeleted, ct);
        return brand != null ? BrandMapper.ToViewModel(brand) : null;
    }

    public async Task<IList<BrandViewModel>> SearchAsync(string? nameContains, string? countryContains, int? establishedYear, bool showDeleted = false, CancellationToken ct = default)
    {
        var items = await _repo.SearchAsync(nameContains, countryContains, establishedYear, showDeleted, ct);
        return BrandMapper.ToViewModels(items);
    }

    public async Task<(IList<BrandViewModel> Items, int TotalCount)> SearchPagedAsync(BrandFilter filter, int pageNumber, int pageSize, CancellationToken ct = default)
    {
        var (items, total) = await _repo.SearchPagedAsync(filter, pageNumber, pageSize, filter.IncludeDeleted, ct);
        return (BrandMapper.ToViewModels(items), total);
    }

    public async Task<BrandViewModel> CreateAsync(BrandRequests.CreateBrandRequest request, CancellationToken ct = default)
    {
        var vm = new BrandViewModel(Guid.NewGuid(),
            request.Name.Trim(),
            request.Country.Trim(),
            request.EstablishedYear,
            null,
            false);

        var entity = _factory.Create(vm);
        var added = await _repo.AddAsync(entity, ct);
        return BrandMapper.ToViewModel(added);
    }

    public async Task<BrandViewModel?> ReplaceAsync(Guid id, BrandRequests.ReplaceBrandRequest request, CancellationToken ct = default)
    {
        var replacement = new Brand(id,
            request.Name.Trim(),
            request.Country.Trim(),
            request.EstablishedYear,
            request.IsDeleted);

        replacement.CreatedDate = request.CreatedDate;

        var updated = await _repo.ReplaceAsync(id, replacement, ct);
        return updated == null ? null : BrandMapper.ToViewModel(updated);
    }

    public async Task<BrandViewModel?> UpdateAsync(Guid id, BrandRequests.UpdateBrandRequest request, CancellationToken ct = default)
    {
        var updated = await _repo.UpdateAsync(id, b =>
        {
            if (request.Name != null) b.Name = request.Name.Trim();
            if (request.Country != null) b.Country = request.Country.Trim();
            if (request.EstablishedYear != null) b.EstablishedYear = request.EstablishedYear.Value;
            if (request.IsDeleted != null) b.IsDeleted = request.IsDeleted.Value;
        }, ct);

        return updated == null ? null : BrandMapper.ToViewModel(updated);
    }

    public Task<bool> SoftDeleteAsync(Guid id, CancellationToken ct = default)
        => _repo.DeleteAsync(id, ct);

    public Task<bool> HardDeleteAsync(Guid id, CancellationToken ct = default)
        => _repo.HardDeleteAsync(id, ct);
}