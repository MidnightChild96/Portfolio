using PopsicleFactoryAPI.Application.Constants;
using PopsicleFactoryAPI.Application.Mapping;
using PopsicleFactoryAPI.Application.ViewModels;
using PopsicleFactoryAPI.Domain.Models;

namespace PopsicleFactoryAPI.Application.Factories;

public class PopsicleFactory : IPopsicleFactory
{
    public Popsicle Create(PopsicleViewModel popsicleVM)
    {
        if (string.IsNullOrWhiteSpace(popsicleVM.Type)) throw new ArgumentException(ApplicationConstants.Validation.TypeRequired, nameof(popsicleVM.Type));
        if (string.IsNullOrWhiteSpace(popsicleVM.Name)) throw new ArgumentException(ApplicationConstants.Validation.NameRequired, nameof(popsicleVM.Name));
        if (string.IsNullOrWhiteSpace(popsicleVM.Flavor)) throw new ArgumentException(ApplicationConstants.Validation.FlavorRequired, nameof(popsicleVM.Flavor));
        if (popsicleVM.Calories <= 0) throw new ArgumentOutOfRangeException(nameof(popsicleVM.Calories), ApplicationConstants.Validation.CaloriesPositive);
        if (popsicleVM.Price < 0) throw new ArgumentOutOfRangeException(nameof(popsicleVM.Price), ApplicationConstants.Validation.PriceNonNegative);
        if (popsicleVM.Quantity < 0) throw new ArgumentOutOfRangeException(nameof(popsicleVM.Quantity), ApplicationConstants.Validation.NegativeQuantity);

        var popsicle = PopsicleMapper.ToEntity(popsicleVM);

        return popsicle;
    }
}