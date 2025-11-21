using PopsicleFactoryAPI.Application.ViewModels;
using PopsicleFactoryAPI.Domain.Models;

namespace PopsicleFactoryAPI.Application.Mapping;

public static class PopsicleMapper
{
    public static PopsicleViewModel ToViewModel(Popsicle popsicle)
        => PopsicleViewModel.FromEntity(popsicle);

    public static Popsicle ToEntity(PopsicleViewModel popsicleVM)
        => popsicleVM.ToEntity();

    public static IList<PopsicleViewModel> ToViewModels(IEnumerable<Popsicle> popsicles)
        => popsicles.Select(ToViewModel).ToList();

    public static IList<Popsicle> ToEntities(IEnumerable<PopsicleViewModel> popsicleVMs)
        => popsicleVMs.Select(ToEntity).ToList();
}