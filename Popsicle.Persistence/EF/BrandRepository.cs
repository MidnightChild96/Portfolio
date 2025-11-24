using Microsoft.EntityFrameworkCore;
using PopsicleFactoryAPI.Domain.Models;
using PopsicleFactoryAPI.Domain.Repository;
using PopsicleFactoryAPI.Domain.Filters;

namespace PopsicleFactoryAPI.Persistence.EF
{
    public class BrandRepository(PopsicleFactoryAPIDbContext db) : IBrandRepository
    {
        private readonly PopsicleFactoryAPIDbContext _db = db;

        public async Task<Brand> AddAsync(Brand brand, CancellationToken ct = default)
        {
            _db.Brands.Add(brand);
            await _db.SaveChangesAsync(ct);
            return brand;
        }

        public async Task<bool> DeleteAsync(Guid id, CancellationToken ct = default)
        {
            var brand = await _db.Brands.FirstOrDefaultAsync(b => b.Id == id, ct);
            if (brand == null || brand.IsDeleted) return false;
            brand.IsDeleted = true;
            await _db.SaveChangesAsync(ct);
            return true;
        }

        public async Task<Brand?> GetByIdAsync(Guid id, bool showDeleted, CancellationToken ct = default)
        {
            var query = _db.Brands.AsQueryable();
            if (!showDeleted) query = query.Where(b => !b.IsDeleted);
            return await query.FirstOrDefaultAsync(b => b.Id == id, ct);
        }

        public async Task<bool> HardDeleteAsync(Guid id, CancellationToken ct = default)
        {
            var brand = await _db.Brands.FirstOrDefaultAsync(b => b.Id == id, ct);
            if (brand == null) return false;
            _db.Brands.Remove(brand);
            await _db.SaveChangesAsync(ct);
            return true;
        }

        public async Task<Brand?> ReplaceAsync(Guid id, Brand replacement, CancellationToken ct = default)
        {
            var brand = await _db.Brands.FirstOrDefaultAsync(b => b.Id == id, ct);
            if (brand == null) return null;

            brand.Replace(replacement.Name,
                          replacement.Country,
                          replacement.EstablishedYear,
                          replacement.CreatedDate,
                          replacement.IsDeleted);

            await _db.SaveChangesAsync(ct);
            return brand;
        }

        public async Task<IList<Brand>> SearchAsync(string? name, string? country, int? year, bool showDeleted, CancellationToken ct = default)
        {
            var query = _db.Brands.AsQueryable();

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(b => b.Name.Equals(name, StringComparison.InvariantCultureIgnoreCase));
            if (!string.IsNullOrWhiteSpace(country))
                query = query.Where(b => b.Country.Equals(country, StringComparison.InvariantCultureIgnoreCase));
            if (year != null)
                query = query.Where(b => b.EstablishedYear == year);
            if (!showDeleted)
                query = query.Where(b => !b.IsDeleted);

            return await query.OrderBy(b => b.Name).ToListAsync(ct);
        }

        public async Task<(IList<Brand> Items, int TotalCount)> SearchPagedAsync(BrandFilter filter, int pageNumber, int pageSize, bool showDeleted, CancellationToken ct = default)
        {
            var query = _db.Brands.AsQueryable();

            if (!filter.IsEmpty)
            {
                if (filter.NameContains != null)
                    query = query.Where(b => filter.NameContains.Contains(b.Name, StringComparison.InvariantCultureIgnoreCase));
                if (filter.CountryContains != null)
                    query = query.Where(b => filter.CountryContains.Contains(b.Country, StringComparison.InvariantCultureIgnoreCase));
                if (filter.EstablishedYear != null)
                    query = query.Where(b => b.EstablishedYear == filter.EstablishedYear);
            }

            if (!showDeleted)
                query = query.Where(b => !b.IsDeleted);

            query = query.OrderBy(b => b.Name);

            var total = await query.CountAsync(ct);
            var items = total == 0
                ? new List<Brand>()
                : await query.Skip((pageNumber - 1) * pageSize)
                             .Take(pageSize)
                             .ToListAsync(ct);

            return (items, total);
        }

        public async Task<Brand?> UpdateAsync(Guid id, Action<Brand> mutator, CancellationToken ct = default)
        {
            var brand = await _db.Brands.FirstOrDefaultAsync(b => b.Id == id, ct);
            if (brand == null) return null;

            mutator(brand);
            await _db.SaveChangesAsync(ct);
            return brand;
        }
    }
}
