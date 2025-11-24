using PopsicleFactoryAPI.Application.ViewModels;
using PopsicleFactoryAPI.Domain.Models;

namespace PopsicleFactoryAPI.Application.Factories
{
    public interface IBrandFactory
    {
        Brand Create(BrandViewModel brandVM);
    }
}
