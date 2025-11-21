using PopsicleFactoryAPI.Application.ViewModels;

namespace PopsicleFactoryAPI.Application.DTOs
{
    public record PaginatedResult<T>(
        IList<T> Items,
        int PageNumber,
        int PageSize,
        int TotalCount,
        int TotalPages);
    public record BulkCreateResult(
        IList<PopsicleViewModel> Created);

    public record BulkUpdateResult(
        IList<PopsicleViewModel> Updated,
        IList<Guid> NotFoundIds);

    public record BulkDeleteResult(
        IList<Guid> DeletedIds,
        IList<Guid> NotFoundIds);
}