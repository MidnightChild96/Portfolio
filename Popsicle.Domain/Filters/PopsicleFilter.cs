using PopsicleFactoryAPI.Domain.Constants;
using PopsicleFactoryAPI.Domain.Models;

namespace PopsicleFactoryAPI.Domain.Filters;

public class PopsicleFilter
{
    public string? TypeContains { get; init; }
    public string? FlavorContains { get; init; }
    public bool? IsSeasonal { get; init; }
    public int? MinCalories { get; init; }
    public int? MaxCalories { get; init; }
    public bool IncludeDeleted { get; init; }

    public bool IsEmpty =>
        TypeContains == null &&
        FlavorContains == null &&
        IsSeasonal == null &&
        MinCalories == null &&
        MaxCalories == null;

    public IEnumerable<string> Validate()
    {
        if (MinCalories is < 0)
            yield return DomainConstants.ValidationMessages.MinCaloriesNegative;
        if (MaxCalories is < 0)
            yield return DomainConstants.ValidationMessages.MaxCaloriesNegative;
        if (MinCalories != null && MaxCalories != null && MinCalories > MaxCalories)
            yield return DomainConstants.ValidationMessages.MinGreaterThanMax;
    }

    public bool Matches(Popsicle popsicle)
    {
        if (TypeContains != null &&
            !popsicle.Type.Contains(TypeContains, StringComparison.OrdinalIgnoreCase))
            return false;

        if (FlavorContains != null &&
            !popsicle.Flavor.Contains(FlavorContains, StringComparison.OrdinalIgnoreCase))
            return false;

        if (IsSeasonal != null && popsicle.IsSeasonal != IsSeasonal.Value)
            return false;

        if (MinCalories != null && popsicle.Calories < MinCalories.Value)
            return false;

        if (MaxCalories != null && popsicle.Calories > MaxCalories.Value)
            return false;

        return true;
    }
}
