using PopsicleFactoryAPI.Application.Mapping;
using PopsicleFactoryAPI.Application.ViewModels;
using PopsicleFactoryAPI.Domain.Models;

namespace PopsicleFactoryAPI.Application.Factories
{
    public class BrandFactory : IBrandFactory
    {
        public Brand Create(BrandViewModel brandVM)
        {          
            return BrandMapper.ToEntity(brandVM);
        }
    }
}
