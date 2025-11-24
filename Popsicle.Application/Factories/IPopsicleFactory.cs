using PopsicleFactoryAPI.Application.ViewModels;
using PopsicleFactoryAPI.Domain.Models;

namespace PopsicleFactoryAPI.Application.Factories;

public interface IPopsicleFactory
{
    Popsicle Create(PopsicleViewModel popsicleVM);
}