using PopsicleFactoryAPI.Application.Constants;
using PopsicleFactoryAPI.Domain.Models;

namespace PopsicleFactoryAPI.Application.Factories;

public class PopsicleFactory : IPopsicleFactory
{
    public Popsicle Create(string type, string name, string flavor, int calories, bool isSeasonal, float price)
    {
        if (string.IsNullOrWhiteSpace(type)) throw new ArgumentException(ApplicationConstants.Validation.TypeRequired, nameof(type));
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException(ApplicationConstants.Validation.NameRequired, nameof(name));
        if (string.IsNullOrWhiteSpace(flavor)) throw new ArgumentException(ApplicationConstants.Validation.FlavorRequired, nameof(flavor));
        if (calories <= 0) throw new ArgumentOutOfRangeException(nameof(calories), ApplicationConstants.Validation.CaloriesPositive);
        if (price < 0) throw new ArgumentOutOfRangeException(nameof(price), ApplicationConstants.Validation.PriceNonNegative);

        type = type.Trim();
        name = name.Trim();
        flavor = flavor.Trim();

        return new Popsicle(Guid.NewGuid(), type, name, flavor, calories, isSeasonal, price: price);
    }
}