using Microsoft.EntityFrameworkCore;
using PopsicleFactoryAPI.Domain.Filters;
using PopsicleFactoryAPI.Domain.Models;
using PopsicleFactoryAPI.Domain.Repository;

namespace PopsicleFactoryAPI.Persistence.EF;

public class PopsicleRepository(PopsicleFactoryDbContext db) : IPopsicleRepository
{
    private readonly PopsicleFactoryDbContext _db = db;

    public async Task<Popsicle?> GetByIdAsync(Guid id, bool showDeleted = false, CancellationToken ct = default)
    {
        var query = _db.Popsicles.AsQueryable();

        if (!showDeleted)
            query = query.Where(pops => !pops.IsDeleted);

        var test = query.ToList();
        return await query.FirstOrDefaultAsync(pops => pops.Id.Equals(id), ct);
    }

    public async Task<Popsicle?> GetByTypeAsync(string type, bool showDeleted = false, CancellationToken ct = default)
    {
        var query = _db.Popsicles.AsQueryable();

        if (!showDeleted)
            query = query.Where(pops => !pops.IsDeleted);

        return await query.FirstOrDefaultAsync(pops => pops.Type.Equals(type, StringComparison.InvariantCultureIgnoreCase), ct);
    }

    public async Task<IList<Popsicle>> SearchAsync(
        string? typeContains,
        string? flavorContains, 
        bool? isSeasonal, 
        bool showDeleted = false, 
        CancellationToken ct = default)
    {
        var query = _db.Popsicles.AsQueryable();
        if (!string.IsNullOrWhiteSpace(typeContains))
            query = query.Where(pops => pops.Type.Equals(typeContains, StringComparison.InvariantCultureIgnoreCase));
        if (!string.IsNullOrWhiteSpace(flavorContains))
            query = query.Where(pops => pops.Flavor.Equals(flavorContains, StringComparison.InvariantCultureIgnoreCase));
        if (isSeasonal != null)
            query = query.Where(pops => pops.IsSeasonal == isSeasonal);
        if(!showDeleted)
            query = query.Where(pops => !pops.IsDeleted);

        return await query
                    .OrderBy(pops => pops.Name)
                    .ThenBy(pops => pops.Type)
                    .ThenBy(pops => pops.Flavor)
                    .ToListAsync(ct);
    }

    public async Task<(IList<Popsicle> Items, int TotalCount)> SearchPagedAsync(
        PopsicleFilter filter, int pageNumber, int pageSize, bool showDeleted = false, CancellationToken ct = default)
    {
        var query = _db.Popsicles.AsQueryable();

        if (!filter.IsEmpty)
        {
            if (filter.TypeContains != null)
                query = query.Where(pops => filter.TypeContains.Contains(pops.Type, StringComparison.InvariantCultureIgnoreCase));
            if (filter.FlavorContains != null)
                query = query.Where(pops => filter.FlavorContains.Contains(pops.Flavor, StringComparison.InvariantCultureIgnoreCase));
            if (filter.IsSeasonal != null)
                query = query.Where(pops => pops.IsSeasonal == filter.IsSeasonal);
            if (filter.MinCalories != null)
                query = query.Where(pops => pops.Calories >= filter.MinCalories);
            if (filter.MaxCalories != null)
                query = query.Where(pops => pops.Calories <= filter.MaxCalories);
            if (!showDeleted)
                query = query.Where(pops => !pops.IsDeleted);
        }

        query = query
                .OrderBy(pops => pops.Name)
                .ThenBy(pops => pops.Type)
                .ThenBy(pops => pops.Flavor);

        var total = await query.CountAsync(ct);
        var items = total == 0
            ? new List<Popsicle>()
            : await query.Skip((pageNumber - 1) * pageSize)
                         .Take(pageSize)
                         .ToListAsync(ct);

        return (items, total);
    }

    public async Task<Popsicle> AddAsync(Popsicle popsicle, CancellationToken ct = default)
    {
        _db.Popsicles.Add(popsicle);
        await _db.SaveChangesAsync(ct);

        return popsicle;
    }

    public async Task<Popsicle?> ReplaceAsync(Guid id, Popsicle replacement, CancellationToken ct = default)
    {
        var popsicle = await _db.Popsicles.FirstOrDefaultAsync(pops => pops.Id == id, ct);

        if (popsicle == null) return null;

        popsicle.Replace(
            replacement.Type,
            replacement.Name, 
            replacement.Flavor,
            replacement.Calories,
            replacement.IsSeasonal,
            replacement.Price);
       
        await _db.SaveChangesAsync(ct);

        return popsicle;
    }

    public async Task<Popsicle?> UpdateAsync(Guid id, Action<Popsicle> mutator, CancellationToken ct = default)
    {
        var popsicle = await _db.Popsicles.FirstOrDefaultAsync(pops => pops.Id == id, ct);
        if (popsicle is null) return null;

        mutator(popsicle);
        await _db.SaveChangesAsync(ct);

        return popsicle;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var popsicle = await _db.Popsicles.FirstOrDefaultAsync(pops => pops.Id == id, ct);

        if (popsicle == null || popsicle.IsDeleted) return false;

        popsicle.IsDeleted = true;

        await _db.SaveChangesAsync(ct);

        return true;
    }
    public async Task<bool> HardDeleteAsync(Guid id, CancellationToken ct = default)
    {
        var popsicle = await _db.Popsicles
                            .IgnoreQueryFilters()
                            .FirstOrDefaultAsync(pops => pops.Id == id, ct);

        if (popsicle == null) return false;

        _db.Popsicles.Remove(popsicle);
        await _db.SaveChangesAsync(ct);

        return true;
    }

    public async Task<IList<Popsicle>> BulkAddAsync(IEnumerable<Popsicle> popsicles, CancellationToken ct = default)
    {
        var popsicleList = popsicles.ToList();

        await _db.Popsicles.AddRangeAsync(popsicleList, ct);
        await _db.SaveChangesAsync(ct);

        return popsicleList;
    }

    public async Task<(IList<Popsicle> Updated, IList<Guid> NotFoundIds)> BulkUpdateAsync(
        IEnumerable<(Guid Id, Action<Popsicle> Mutator)> popsToUpdate, CancellationToken ct = default)
    {
        var ids = popsToUpdate.Select(pops => pops.Id).Distinct().ToList();
        var popsicles = await _db.Popsicles.Where(pops => ids.Contains(pops.Id)).ToListAsync(ct);

        var popsicleList = new List<Popsicle>();
        var notFound = new List<Guid>();

        var lookup = popsicles.ToDictionary(pops => pops.Id);
        foreach (var (id, mutator) in popsToUpdate)
        {
            if (lookup.TryGetValue(id, out var popsicle))
            {
                mutator(popsicle);
                popsicleList.Add(popsicle);
            }
            else notFound.Add(id);
        }

        if (popsicleList.Count > 0) await _db.SaveChangesAsync(ct);

        return (popsicleList, notFound);
    }

    public async Task<(IList<Guid> DeletedIds, IList<Guid> NotFoundIds)> BulkDeleteAsync(
        IEnumerable<Guid> ids, CancellationToken ct = default)
    {
        var idList = ids.Distinct().ToList();
        var popsicles = await _db.Popsicles.Where(pops => idList.Contains(pops.Id)).ToListAsync(ct);

        var deletedIds = new List<Guid>();
        var foundIds = popsicles.Select(pops => pops.Id).ToHashSet();

        foreach (var popsicle in popsicles)
        {
            if (!popsicle.IsDeleted)
            {
                popsicle.IsDeleted = true;
                deletedIds.Add(popsicle.Id);
            }
        }

        if (deletedIds.Count > 0)
            await _db.SaveChangesAsync(ct);

        var notFound = idList.Where(id => !foundIds.Contains(id)).ToList();

        return (deletedIds, notFound);
    }

    public async Task<(IList<Guid> DeletedIds, IList<Guid> NotFoundIds)> BulkHardDeleteAsync(
        IEnumerable<Guid> ids, CancellationToken ct = default)
    {
        var idList = ids.Distinct().ToList();

        var popsicles = await _db.Popsicles.IgnoreQueryFilters()
            .Where(pops => idList.Contains(pops.Id))
            .ToListAsync(ct);

        var foundIds = popsicles.Select(pops => pops.Id).ToHashSet();
        var notFound = idList.Where(id => !foundIds.Contains(id)).ToList();

        if (popsicles.Count > 0)
        {
            _db.Popsicles.RemoveRange(popsicles);
            await _db.SaveChangesAsync(ct);
        }

        return (foundIds.ToList(), notFound);
    }
}