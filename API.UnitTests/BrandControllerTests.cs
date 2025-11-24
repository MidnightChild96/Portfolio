using System.Collections.Concurrent;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using PopsicleFactoryAPI.API.Controllers;
using PopsicleFactoryAPI.Application.DTOs;
using PopsicleFactoryAPI.Application.Factories;
using PopsicleFactoryAPI.Application.Services;
using PopsicleFactoryAPI.Application.ViewModels;
using PopsicleFactoryAPI.Domain.Filters;
using PopsicleFactoryAPI.Domain.Models;
using PopsicleFactoryAPI.Domain.Repository;

namespace PopsicleFactoryAPI.UnitTests
{
    // In-memory test repository
    public class TestBrandRepository : IBrandRepository
    {
        private readonly ConcurrentDictionary<Guid, Brand> _data = new();
        public Guid FirstId { get; }

        public TestBrandRepository()
        {
            FirstId = Guid.Parse("10000000-0000-0000-0000-000000000001");
            Seed(new Brand(FirstId, "Arctic Chill", "USA", 1998, false));
            Seed(new Brand(Guid.Parse("10000000-0000-0000-0000-000000000002"), "SunBurst Naturals", "Canada", 2005, false));
            Seed(new Brand(Guid.Parse("10000000-0000-0000-0000-000000000003"), "TropiCool Creations", "Brazil", 2012, false));
            Seed(new Brand(Guid.Parse("10000000-0000-0000-0000-000000000004"), "Glacier Peak Treats", "Iceland", 1991, false));
            Seed(new Brand(Guid.Parse("10000000-0000-0000-0000-000000000005"), "Velvet Freeze Co", "France", 1984, false));
        }

        private void Seed(Brand brand) => _data[brand.Id] = brand;

        public Task<Brand> AddAsync(Brand brand, CancellationToken ct = default)
        {
            _data[brand.Id] = brand;
            return Task.FromResult(brand);
        }

        public Task<bool> DeleteAsync(Guid id, CancellationToken ct = default)
        {
            if (_data.TryGetValue(id, out var brand) && !brand.IsDeleted)
            {
                brand.IsDeleted = true;
                return Task.FromResult(true);
            }
            return Task.FromResult(false);
        }

        public Task<Brand?> GetByIdAsync(Guid id, bool showDeleted, CancellationToken ct = default)
        {
            if (_data.TryGetValue(id, out var b))
            {
                if (!showDeleted && b.IsDeleted) return Task.FromResult<Brand?>(null);
                return Task.FromResult<Brand?>(b);
            }
            return Task.FromResult<Brand?>(null);
        }

        public Task<bool> HardDeleteAsync(Guid id, CancellationToken ct = default)
            => Task.FromResult(_data.TryRemove(id, out _));

        public Task<Brand?> ReplaceAsync(Guid id, Brand replacement, CancellationToken ct = default)
        {
            if (!_data.TryGetValue(id, out var existing) || existing.IsDeleted)
                return Task.FromResult<Brand?>(null);
            existing.Replace(replacement.Name, replacement.Country, replacement.EstablishedYear, replacement.CreatedDate, replacement.IsDeleted);
            return Task.FromResult<Brand?>(existing);
        }

        public Task<IList<Brand>> SearchAsync(string? name, string? country, int? year, bool showDeleted, CancellationToken ct = default)
        {
            IEnumerable<Brand> q = _data.Values;
            if (!showDeleted) q = q.Where(b => !b.IsDeleted);
            if (!string.IsNullOrWhiteSpace(name)) q = q.Where(b => b.Name.Contains(name, StringComparison.OrdinalIgnoreCase));
            if (!string.IsNullOrWhiteSpace(country)) q = q.Where(b => b.Country.Contains(country, StringComparison.OrdinalIgnoreCase));
            if (year != null) q = q.Where(b => b.EstablishedYear == year);
            q = q.OrderBy(b => b.Name);
            return Task.FromResult<IList<Brand>>(q.ToList());
        }

        public Task<(IList<Brand> Items, int TotalCount)> SearchPagedAsync(BrandFilter filter, int pageNumber, int pageSize, bool showDeleted, CancellationToken ct = default)
        {
            IEnumerable<Brand> q = _data.Values;
            if (!showDeleted) q = q.Where(b => !b.IsDeleted);
            if (!filter.IsEmpty)
            {
                if (filter.NameContains != null)
                    q = q.Where(b => b.Name.Contains(filter.NameContains, StringComparison.OrdinalIgnoreCase));
                if (filter.CountryContains != null)
                    q = q.Where(b => b.Country.Contains(filter.CountryContains, StringComparison.OrdinalIgnoreCase));
                if (filter.EstablishedYear != null)
                    q = q.Where(b => b.EstablishedYear == filter.EstablishedYear);
            }
            q = q.OrderBy(b => b.Name);
            var total = q.Count();
            var items = total == 0 ? new List<Brand>() : q.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();
            return Task.FromResult<(IList<Brand>, int)>((items, total));
        }

        public Task<Brand?> UpdateAsync(Guid id, Action<Brand> mutator, CancellationToken ct = default)
        {
            if (!_data.TryGetValue(id, out var brand) || brand.IsDeleted)
                return Task.FromResult<Brand?>(null);
            mutator(brand);
            return Task.FromResult<Brand?>(brand);
        }
    }

    public class TestBrandFactory : IBrandFactory
    {
        public Brand Create(BrandViewModel brandVM) => brandVM.ToEntity();
    }

    public class BrandControllerTests
    {
        private readonly TestBrandRepository _repo;
        private readonly IBrandAppService _service;
        private readonly BrandController _controller;

        public BrandControllerTests()
        {
            _repo = new TestBrandRepository();
            _service = new BrandAppService(_repo, new TestBrandFactory());
            _controller = new BrandController(_service);
        }

        [Fact]
        public async Task GetById_Found_ReturnsOk()
        {
            // Arrange
            var id = _repo.FirstId;

            // Act
            var result = await _controller.GetById(id, false, CancellationToken.None);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var vm = Assert.IsType<BrandViewModel>(ok.Value);
            Assert.Equal("Arctic Chill", vm.Name);
            Assert.Equal("USA", vm.Country);
        }

        [Fact]
        public async Task GetById_NotFound_ReturnsNotFound()
        {
            // Arrange
            var id = Guid.NewGuid();

            // Act
            var result = await _controller.GetById(id, false, CancellationToken.None);

            // Assert
            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task Search_ByCountry_ReturnsFiltered()
        {
            // Arrange
            string countryContains = "can";

            // Act
            var result = await _controller.Search(null, countryContains, null, false, CancellationToken.None);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var items = Assert.IsAssignableFrom<IList<BrandViewModel>>(ok.Value);
            Assert.Single(items);
            Assert.Equal("Canada", items[0].Country);
        }

        [Fact]
        public async Task SearchPaged_Pagination_Works()
        {
            // Arrange
            int pageSize = 2;

            // Act
            var page1 = await _controller.SearchPaged(null, null, null, false, 1, pageSize, CancellationToken.None);
            var page2 = await _controller.SearchPaged(null, null, null, false, 2, pageSize, CancellationToken.None);

            // Assert
            var ok1 = Assert.IsType<OkObjectResult>(page1.Result);
            var pr1 = Assert.IsType<PaginatedResult<BrandViewModel>>(ok1.Value);
            Assert.Equal(pageSize, pr1.Items.Count);

            var ok2 = Assert.IsType<OkObjectResult>(page2.Result);
            var pr2 = Assert.IsType<PaginatedResult<BrandViewModel>>(ok2.Value);
            Assert.Equal(pageSize, pr2.Items.Count);
            Assert.NotEqual(pr1.Items[0].Id, pr2.Items[0].Id);
        }

        [Fact]
        public async Task Create_Valid_ReturnsCreated()
        {
            // Arrange
            var req = new BrandRequests.CreateBrandRequest("New Brand", "Germany", 2020);

            // Act
            var result = await _controller.Create(req, CancellationToken.None);

            // Assert
            var created = Assert.IsType<CreatedAtActionResult>(result.Result);
            var vm = Assert.IsType<BrandViewModel>(created.Value);
            Assert.Equal("New Brand", vm.Name);
            Assert.Equal("Germany", vm.Country);
            Assert.Equal(2020, vm.EstablishedYear);
        }

        [Fact]
        public async Task Create_InvalidModel_ReturnsValidationProblem()
        {
            // Arrange
            var req = new BrandRequests.CreateBrandRequest("A", "", 2020);
            AddModelErrors(req);

            // Act
            var result = await _controller.Create(req, CancellationToken.None);

            // Assert
            var bad = Assert.IsType<ObjectResult>(result.Result);
            Assert.Null(bad.StatusCode);
        }

        [Fact]
        public async Task Replace_Found_ReturnsOk()
        {
            // Arrange
            var req = new BrandRequests.ReplaceBrandRequest("Arctic Chill R", "USA-R", 1999, DateTime.UtcNow, false);

            // Act
            var result = await _controller.Replace(_repo.FirstId, req, CancellationToken.None);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var vm = Assert.IsType<BrandViewModel>(ok.Value);
            Assert.Equal("Arctic Chill R", vm.Name);
            Assert.Equal("USA-R", vm.Country);
            Assert.Equal(1999, vm.EstablishedYear);
        }

        [Fact]
        public async Task Replace_NotFound_ReturnsNotFound()
        {
            // Arrange
            var req = new BrandRequests.ReplaceBrandRequest("Ghost", "Nowhere", 2000, DateTime.UtcNow, false);

            // Act
            var result = await _controller.Replace(Guid.NewGuid(), req, CancellationToken.None);

            // Assert
            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task Update_Partial_ReturnsOk()
        {
            // Arrange
            var req = new BrandRequests.UpdateBrandRequest("Arctic Chill Updated", null, null, null, null);

            // Act
            var result = await _controller.Update(_repo.FirstId, req, CancellationToken.None);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var vm = Assert.IsType<BrandViewModel>(ok.Value);
            Assert.Equal("Arctic Chill Updated", vm.Name);
            Assert.Equal("USA", vm.Country); // unchanged
        }

        [Fact]
        public async Task Update_NotFound_ReturnsNotFound()
        {
            // Arrange
            var req = new BrandRequests.UpdateBrandRequest("Missing", null, null, null, null);

            // Act
            var result = await _controller.Update(Guid.NewGuid(), req, CancellationToken.None);

            // Assert
            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task SoftDelete_Found_ReturnsNoContent()
        {
            // Arrange
            var id = _repo.FirstId;

            // Act
            var result = await _controller.SoftDelete(id, CancellationToken.None);

            // Assert
            Assert.IsType<NoContentResult>(result);
            var brand = await _repo.GetByIdAsync(id, showDeleted: true);
            Assert.True(brand!.IsDeleted);
        }

        [Fact]
        public async Task SoftDelete_NotFound_ReturnsNotFound()
        {
            // Arrange
            var id = Guid.NewGuid();

            // Act
            var result = await _controller.SoftDelete(id, CancellationToken.None);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task HardDelete_Found_ReturnsNoContent()
        {
            // Arrange
            var id = _repo.FirstId;

            // Act
            var result = await _controller.HardDelete(id, CancellationToken.None);

            // Assert
            Assert.IsType<NoContentResult>(result);
            var brand = await _repo.GetByIdAsync(id, showDeleted: true);
            Assert.Null(brand);
        }

        [Fact]
        public async Task HardDelete_NotFound_ReturnsNotFound()
        {
            // Arrange
            var id = Guid.NewGuid();

            // Act
            var result = await _controller.HardDelete(id, CancellationToken.None);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task SearchPaged_ExcludeDeleted_OmitsSoftDeleted()
        {
            // Arrange
            var id = _repo.FirstId;
            await _controller.SoftDelete(id, CancellationToken.None);

            // Act
            var page = await _controller.SearchPaged(null, null, null, false, 1, 50, CancellationToken.None);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(page.Result);
            var pr = Assert.IsType<PaginatedResult<BrandViewModel>>(ok.Value);
            Assert.DoesNotContain(pr.Items, b => b.Id == id);
        }

        [Fact]
        public async Task SearchPaged_IncludeDeleted_IncludesSoftDeleted()
        {
            // Arrange
            var id = _repo.FirstId;
            await _controller.SoftDelete(id, CancellationToken.None);

            // Act
            var page = await _controller.SearchPaged(null, null, null, true, 1, 50, CancellationToken.None);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(page.Result);
            var pr = Assert.IsType<PaginatedResult<BrandViewModel>>(ok.Value);
            Assert.Contains(pr.Items, b => b.Id == id && b.IsDeleted == true);
        }

        private void AddModelErrors(object request)
        {
            var context = new ValidationContext(request);
            var results = new List<ValidationResult>();
            if (!Validator.TryValidateObject(request, context, results, true))
            {
                foreach (var r in results)
                    _controller.ModelState.AddModelError(r.MemberNames.FirstOrDefault() ?? "", r.ErrorMessage ?? "Validation error");
            }
        }
    }
}