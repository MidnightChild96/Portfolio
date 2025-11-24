using PopsicleFactoryAPI.Application.ViewModels;
using PopsicleFactoryAPI.Domain.Models;

namespace PopsicleFactoryAPI.Application.Mapping
{
    public static class BrandMapper
    {
        public static BrandViewModel ToViewModel(Brand brand)
            => BrandViewModel.FromEntity(brand);

        public static Brand ToEntity(BrandViewModel brandVM)
            => brandVM.ToEntity();

        public static IList<BrandViewModel> ToViewModels(IEnumerable<Brand> brands)
            => brands.Select(ToViewModel).ToList();
    }
}
