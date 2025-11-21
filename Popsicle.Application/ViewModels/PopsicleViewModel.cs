using PopsicleFactoryAPI.Application.Constants;
using PopsicleFactoryAPI.Domain.Models;

namespace PopsicleFactoryAPI.Application.ViewModels;

public sealed record PopsicleViewModel(
    Guid Id,
    string Type,
    string Name,
    string Flavor,
    int Calories,
    bool IsSeasonal,
    bool IsDeleted,
    float Price,
    DateTime CreatedDate,
    string DisplayName,
    string CalorieCategory,
    string SeasonalStatus)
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
            popsicle.IsSeasonal,
            popsicle.IsDeleted,
            popsicle.Price,
            popsicle.CreatedDate,
            displayName,
            calorieCategory,
            seasonalStatus);
    }

    public Popsicle ToEntity()
        => new(Id, Type, Name, Flavor, Calories, IsSeasonal, IsDeleted, Price);
}