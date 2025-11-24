using System.ComponentModel.DataAnnotations;

namespace PopsicleFactoryAPI.Application.DTOs;

public record CreatePopsicleRequest(
    [Required, MinLength(2), MaxLength(100)] string Type,
    [Required, MinLength(2), MaxLength(100)] string Name,
    [Required, MinLength(2), MaxLength(100)] string Flavor,
    [Range(1, 500)] int Calories,
    [Range(0, 1000)] int Quantity,
    bool IsSeasonal,
    [Range(0, 1000)] float Price);

public record ReplacePopsicleRequest(
    [Required, MinLength(2), MaxLength(100)] string Type,
    [Required, MinLength(2), MaxLength(100)] string Name,
    [Required, MinLength(2), MaxLength(100)] string Flavor,
    [Required, Range(1, 500)] int Calories,
    [Required, Range(0, 1000)] int Quantity,
    [Required] DateTime CreatedDate,
    [Required] bool IsSeasonal,
    [Required, Range(0, 1000)] float Price);

public record UpdatePopsicleRequest(
    [MinLength(2), MaxLength(100)] string? Type,
    [MinLength(2), MaxLength(100)] string? Name,
    [MinLength(2), MaxLength(100)] string? Flavor,
    [Range(1, 500)] int? Calories,
    [Range(0, 1000)] int? Quantity,
    bool? IsSeasonal,
    [Range(0, 1000)] float? Price);

public record SearchPopsiclesRequest(
    string? TypeContains,
    string? FlavorContains,
    bool? IsSeasonal,
    int? MinCalories,
    int? MaxCalories,
    int? Quantity,
    int PageNumber = 1,
    int PageSize = 20);

public record BulkCreatePopsiclesRequest(
    [Required, MinLength(1)] List<CreatePopsicleRequest> Items);

public record BulkUpdatePopsicleItem(
    [Required] Guid Id,
    [MinLength(2), MaxLength(100)] string? Type,
    [MinLength(2), MaxLength(100)] string? Name,
    [MinLength(2), MaxLength(100)] string? Flavor,
    [Range(1, 500)] int? Calories,
    [Range(0, 1000)] float? Price,
    [Range(0, 1000)] int Quantity,
    bool? IsSeasonal);

public record BulkUpdatePopsiclesRequest(
    [Required, MinLength(1)] List<BulkUpdatePopsicleItem> Items);

public record BulkDeletePopsiclesRequest(
    [Required, MinLength(1)] List<Guid> Ids);