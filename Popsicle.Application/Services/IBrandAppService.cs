using PopsicleFactoryAPI.Application.DTOs;
using PopsicleFactoryAPI.Domain.Filters;
using PopsicleFactoryAPI.Application.ViewModels;

namespace PopsicleFactoryAPI.Application.Services;

public interface IBrandAppService
{
    Task<BrandViewModel?> GetByIdAsync(Guid id, bool showDeleted = false, CancellationToken ct = default);
    Task<IList<BrandViewModel>> SearchAsync(string? nameContains, string? countryContains, int? establishedYear, bool showDeleted = false, CancellationToken ct = default);
    Task<(IList<BrandViewModel> Items, int TotalCount)> SearchPagedAsync(BrandFilter filter, int pageNumber, int pageSize, CancellationToken ct = default);
    Task<BrandViewModel> CreateAsync(BrandRequests.CreateBrandRequest request, CancellationToken ct = default);
    Task<BrandViewModel?> ReplaceAsync(Guid id, BrandRequests.ReplaceBrandRequest request, CancellationToken ct = default);
    Task<BrandViewModel?> UpdateAsync(Guid id, BrandRequests.UpdateBrandRequest request, CancellationToken ct = default);
    Task<bool> SoftDeleteAsync(Guid id, CancellationToken ct = default);
    Task<bool> HardDeleteAsync(Guid id, CancellationToken ct = default);
}