using PopsicleFactoryAPI.Domain.Models;

namespace PopsicleFactoryAPI.Domain.Filters
{
    public class BrandFilter
    {
        public string? NameContains { get; init; }
        public string? CountryContains { get; init; }
        public int? EstablishedYear { get; init; }
        public bool IncludeDeleted { get; init; }

        public bool IsEmpty =>
        NameContains == null &&
        CountryContains == null &&
        EstablishedYear == null;

        public bool Matches(Brand brand)
        {
            if (NameContains != null &&
                !NameContains.Contains(brand.Name, StringComparison.OrdinalIgnoreCase))
                return false;

            if (CountryContains != null &&
                !CountryContains.Contains(brand.Country, StringComparison.OrdinalIgnoreCase))
                return false;

            if (EstablishedYear != null && brand.EstablishedYear != EstablishedYear)
                return false;

            return true;
        }
    }
}
