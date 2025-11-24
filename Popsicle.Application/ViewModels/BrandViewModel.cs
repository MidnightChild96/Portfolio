using PopsicleFactoryAPI.Application.Constants;
using PopsicleFactoryAPI.Domain.Models;

namespace PopsicleFactoryAPI.Application.ViewModels
{
    public class BrandViewModel(Guid id, string name, string country, int establishedYear, DateTime? createdDate, bool? isDeleted)
    {
        public Guid Id { get; set; } = id;
        public string Name { get; set; } = name;
        public string Country { get; set; } = country;
        public int EstablishedYear { get; set; } = establishedYear;
        public DateTime? CreatedDate { get; set; } = createdDate;
        public bool? IsDeleted { get; set; } = isDeleted;

        public static BrandViewModel FromEntity(Brand brand)
        {
            ArgumentNullException.ThrowIfNull(brand);

            return new BrandViewModel(
                brand.Id,
                brand.Name,
                brand.Country,
                brand.EstablishedYear,
                brand.CreatedDate,
                brand.IsDeleted
                );
        }

        public Brand ToEntity()
        => new(Id, Name, Country, EstablishedYear, false);
    }
}
