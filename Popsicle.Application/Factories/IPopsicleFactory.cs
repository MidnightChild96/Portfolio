using PopsicleFactoryAPI.Domain.Models;

namespace PopsicleFactoryAPI.Application.Factories;

public interface IPopsicleFactory
{
    Popsicle Create(string type, string name, string flavor, int calories, bool isSeasonal, float price);
}