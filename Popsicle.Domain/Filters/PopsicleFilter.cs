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
    public int? Quantity { get; init; }
    public bool IncludeDeleted { get; init; }

    public bool IsEmpty =>
        TypeContains == null &&
        FlavorContains == null &&
        IsSeasonal == null &&
        MinCalories == null &&
        MaxCalories == null &&
        Quantity == null;

    public IEnumerable<string> Validate()
    {
        if (MinCalories < 0)
            yield return DomainConstants.ValidationMessages.MinCaloriesNegative;
        if (MaxCalories < 0)
            yield return DomainConstants.ValidationMessages.MaxCaloriesNegative;
        if (MinCalories != null && MaxCalories != null && MinCalories > MaxCalories)
            yield return DomainConstants.ValidationMessages.MinGreaterThanMax;
        if(Quantity < 0)
            yield return DomainConstants.ValidationMessages.NegativeQuantity;
    }

    public bool Matches(Popsicle popsicle)
    {
        if (TypeContains != null &&
            !TypeContains.Contains(popsicle.Type, StringComparison.OrdinalIgnoreCase))
            return false;

        if (FlavorContains != null &&
            !FlavorContains.Contains(popsicle.Flavor, StringComparison.OrdinalIgnoreCase))
            return false;

        if (IsSeasonal != null && popsicle.IsSeasonal != IsSeasonal.Value)
            return false;

        if (MinCalories != null && popsicle.Calories < MinCalories.Value)
            return false;

        if (MaxCalories != null && popsicle.Calories > MaxCalories.Value)
            return false;

        if(Quantity != null && popsicle.Quantity < Quantity.Value)
            return false;

        return true;
    }
}
