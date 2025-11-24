using PopsicleFactoryAPI.Application.Constants;
using PopsicleFactoryAPI.Domain.Models;

namespace PopsicleFactoryAPI.Application.ViewModels;

public record PopsicleViewModel(
    Guid Id,
    string Type,
    string Name,
    string Flavor,
    int Calories,
    int Quantity,
    bool IsSeasonal,
    float Price,
    bool IsDeleted = false,
    DateTime? CreatedDate = null,
    string? DisplayName = null,
    string? CalorieCategory = null,
    string? SeasonalStatus = null)
{
    public static PopsicleViewModel FromEntity(Popsicle popsicle)
    {
        ArgumentNullException.ThrowIfNull(popsicle);

        var displayName = string.Format(ApplicationConstants.ViewModel.DisplayNameFormat, popsicle.Flavor, popsicle.Type);
        var calorieCategory = popsicle.Calories switch
        {
            <= 80  => ApplicationConstants.ViewModel.CalorieCategories.Light,
            <= 120 => ApplicationConstants.ViewModel.CalorieCategories.Regular,
            _      => ApplicationConstants.ViewModel.CalorieCategories.Indulgent
        };
        var seasonalStatus = popsicle.IsSeasonal
            ? ApplicationConstants.ViewModel.SeasonalStatuses.Seasonal
            : ApplicationConstants.ViewModel.SeasonalStatuses.YearRound;

        return new PopsicleViewModel(
            popsicle.Id,
            popsicle.Type,
            popsicle.Name,
            popsicle.Flavor,
            popsicle.Calories,
            popsicle.Quantity,
            popsicle.IsSeasonal,
            popsicle.Price,
            popsicle.IsDeleted,
            popsicle.CreatedDate,
            displayName,
            calorieCategory,
            seasonalStatus);
    }

    public Popsicle ToEntity()
        => new(Id, Type, Name, Flavor, Calories, Quantity, IsSeasonal, IsDeleted, Price);
}