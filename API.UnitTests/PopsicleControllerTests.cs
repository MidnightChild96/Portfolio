using System.Collections.Concurrent;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using PopsicleFactoryAPI.API.Controllers;
using PopsicleFactoryAPI.Application.DTOs;
using PopsicleFactoryAPI.Application.Factories;
using PopsicleFactoryAPI.Application.Services;
using PopsicleFactoryAPI.Application.ViewModels;
using PopsicleFactoryAPI.Domain.Errors;
using PopsicleFactoryAPI.Domain.Filters;
using PopsicleFactoryAPI.Domain.Models;
using PopsicleFactoryAPI.Domain.Repository;

namespace PopsicleFactoryAPI.UnitTests
{
    public class TestPopsicleRepository : IPopsicleRepository
    {
        private readonly ConcurrentDictionary<Guid, Popsicle> _data = new();
        public Guid firstRowId { get; }
        private static readonly Guid DefaultBrandId = Guid.Parse("10000000-0000-0000-0000-000000000001");

        public TestPopsicleRepository()
        {
            firstRowId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
            Seed(new Popsicle(firstRowId, "classic", "Classic Cherry", "Cherry", 80, 100, false, price: 2.00f) { BrandId = DefaultBrandId });
            Seed(new Popsicle(Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "summer", "Hot Mango", "Mango", 95, 120, true, price: 2.75f) { BrandId = DefaultBrandId });
            Seed(new Popsicle(Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc"), "tropical", "Pineapple Galore", "Pineapple", 90, 90, true, price: 2.60f) { BrandId = DefaultBrandId });
            Seed(new Popsicle(Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd"), "berry", "StrawVery", "Strawberry", 85, 75, false, price: 2.25f) { BrandId = DefaultBrandId });
            Seed(new Popsicle(Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"), "citrus", "Orange You Glad", "Orange", 70, 50, false, price: 1.95f) { BrandId = DefaultBrandId });
            Seed(new Popsicle(Guid.Parse("ffffffff-ffff-ffff-ffff-ffffffffffff"), "green", "Lemon or Lime", "Lime", 65, 40, true, price: 1.90f) { BrandId = DefaultBrandId });
        }

        private void Seed(Popsicle popsicle) => _data[popsicle.Id] = popsicle;

        public Task<Popsicle?> GetByIdAsync(Guid id, bool showDeleted = false, CancellationToken ct = default)
        {
            if (_data.TryGetValue(id, out var popsicle))
            {
                if (!showDeleted && popsicle.IsDeleted) return Task.FromResult<Popsicle?>(null);
                return Task.FromResult<Popsicle?>(popsicle);
            }
            return Task.FromResult<Popsicle?>(null);
        }

        public Task<IList<Popsicle>> SearchAsync(string? typeContains, string? flavorContains, bool? isSeasonal, bool showDeleted = false, CancellationToken ct = default)
        {
            IEnumerable<Popsicle> query = _data.Values;
            if (!string.IsNullOrWhiteSpace(typeContains))
                query = query.Where(pops => pops.Type.Contains(typeContains, StringComparison.OrdinalIgnoreCase));
            if (!string.IsNullOrWhiteSpace(flavorContains))
                query = query.Where(pops => pops.Flavor.Contains(flavorContains, StringComparison.OrdinalIgnoreCase));
            if (isSeasonal is not null)
                query = query.Where(pops => pops.IsSeasonal == isSeasonal);
            if (!showDeleted)
                query = query.Where(pops => !pops.IsDeleted);
            query = query.OrderBy(pops => pops.Type).ThenBy(pops => pops.Flavor);
            return Task.FromResult<IList<Popsicle>>(query.ToList());
        }

        public Task<(IList<Popsicle> Items, int TotalCount)> SearchPagedAsync(PopsicleFilter filter, int pageNumber, int pageSize, CancellationToken ct = default)
        {
            IEnumerable<Popsicle> query = _data.Values;
            if (!filter.IncludeDeleted)
                query = query.Where(p => !p.IsDeleted);
            if (!filter.IsEmpty)
                query = query.Where(filter.Matches);
            query = query.OrderBy(p => p.Type).ThenBy(p => p.Flavor);
            var total = query.Count();
            var items = total == 0 ? new List<Popsicle>() : query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();
            return Task.FromResult<(IList<Popsicle>, int)>((items, total));
        }

        public Task<Popsicle> AddAsync(Popsicle popsicle, CancellationToken ct = default)
        {
            _data[popsicle.Id] = popsicle;
            return Task.FromResult(popsicle);
        }

        public Task<Popsicle?> ReplaceAsync(Guid id, Popsicle replacement, CancellationToken ct = default)
        {
            if (!_data.ContainsKey(id) || _data[id].IsDeleted) return Task.FromResult<Popsicle?>(null);
            replacement.BrandId = _data[id].BrandId;
            _data[id] = replacement;
            return Task.FromResult<Popsicle?>(replacement);
        }

        public Task<Popsicle?> UpdateAsync(Guid id, Action<Popsicle> mutator, CancellationToken ct = default)
        {
            if (!_data.TryGetValue(id, out var existing) || existing.IsDeleted)
                return Task.FromResult<Popsicle?>(null);
            mutator(existing);
            return Task.FromResult<Popsicle?>(existing);
        }

        public Task<bool> DeleteAsync(Guid id, CancellationToken ct = default)
        {
            if (_data.TryGetValue(id, out var popsicle) && !popsicle.IsDeleted)
            {
                popsicle.IsDeleted = true;
                return Task.FromResult(true);
            }
            return Task.FromResult(false);
        }

        public Task<bool> HardDeleteAsync(Guid id, CancellationToken ct = default)
            => Task.FromResult(_data.TryRemove(id, out _));

        public Task<(IList<Guid> DeletedIds, IList<Guid> NotFoundIds)> BulkDeleteAsync(IEnumerable<Guid> ids, CancellationToken ct = default)
        {
            var deleted = new List<Guid>();
            var nf = new List<Guid>();
            foreach (var id in ids)
            {
                if (_data.TryGetValue(id, out var p) && !p.IsDeleted)
                {
                    p.IsDeleted = true;
                    deleted.Add(id);
                }
                else nf.Add(id);
            }
            return Task.FromResult<(IList<Guid>, IList<Guid>)>((deleted, nf));
        }

        public Task<(IList<Guid> DeletedIds, IList<Guid> NotFoundIds)> BulkHardDeleteAsync(IEnumerable<Guid> ids, CancellationToken ct = default)
        {
            var deleted = new List<Guid>();
            var notFound = new List<Guid>();
            foreach (var id in ids)
            {
                if (_data.TryRemove(id, out _)) deleted.Add(id);
                else notFound.Add(id);
            }
            return Task.FromResult<(IList<Guid>, IList<Guid>)>((deleted, notFound));
        }

        public Task<IList<Popsicle>> BulkAddAsync(IEnumerable<Popsicle> popsicles, CancellationToken ct = default)
        {
            var popsicleList = popsicles.ToList();
            foreach (var popsicle in popsicleList)
            {
                if (popsicle.BrandId == Guid.Empty)
                    popsicle.BrandId = DefaultBrandId;
                _data[popsicle.Id] = popsicle;
            }
            return Task.FromResult<IList<Popsicle>>(popsicleList);
        }

        public Task<(IList<Popsicle> Updated, IList<Guid> NotFoundIds)> BulkUpdateAsync(IEnumerable<(Guid Id, Action<Popsicle> Mutator)> updates, CancellationToken ct = default)
        {
            var popsicleList = new List<Popsicle>();
            var notFound = new List<Guid>();
            foreach (var (id, mutator) in updates)
            {
                if (_data.TryGetValue(id, out var popsicle) && !popsicle.IsDeleted)
                {
                    mutator(popsicle);
                    popsicleList.Add(popsicle);
                }
                else notFound.Add(id);
            }
            return Task.FromResult<(IList<Popsicle>, IList<Guid>)>((popsicleList, notFound));
        }
    }

    public class TestPopsicleFactory : IPopsicleFactory
    {
        private static readonly Guid DefaultBrandId = Guid.Parse("10000000-0000-0000-0000-000000000001");

        public Popsicle Create(PopsicleViewModel popsicleVM)
        {
            return new Popsicle(
                popsicleVM.Id,
                popsicleVM.Type,
                popsicleVM.Name,
                popsicleVM.Flavor,
                popsicleVM.Calories,
                popsicleVM.Quantity,
                popsicleVM.IsSeasonal,
                popsicleVM.IsDeleted,
                popsicleVM.Price)
            {
                BrandId = DefaultBrandId
            };
        }
    }

    public class PopsicleControllerTests
    {
        private readonly TestPopsicleRepository _repo;
        private readonly IPopsicleAppService _service;
        private readonly PopsicleController _controller;

        public PopsicleControllerTests()
        {
            _repo = new TestPopsicleRepository();
            _service = new PopsicleAppService(_repo, new TestPopsicleFactory());
            _controller = new PopsicleController(_service);
        }

        [Fact]
        public async Task GetById_Found_ReturnsOk()
        {
            // Arrange
            var id = _repo.firstRowId;

            // Act
            var result = await _controller.GetById(id, CancellationToken.None);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var vm = Assert.IsType<PopsicleViewModel>(ok.Value);
            Assert.Equal("classic", vm.Type);
            Assert.Equal("Cherry", vm.Flavor);
        }

        [Fact]
        public async Task GetById_NotFound_ThrowsEntityNotFound()
        {
            // Arrange
            var id = Guid.NewGuid();

            // Act
            var act = () => _controller.GetById(id, CancellationToken.None);

            // Assert
            await Assert.ThrowsAsync<EntityNotFoundException>(act);
        }

        [Fact]
        public async Task Search_FilterByFlavor_ReturnsMatching()
        {
            // Arrange
            var req = new SearchPopsiclesRequest(null, "Mango", null, null, null, null, 1, 10);

            // Act
            var result = await _controller.Search(req, CancellationToken.None);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var items = Assert.IsAssignableFrom<IEnumerable<PopsicleViewModel>>(ok.Value);
            Assert.NotEmpty(items);
            Assert.All(items, p => Assert.Contains("Mango", p.Flavor, StringComparison.OrdinalIgnoreCase));
        }

        [Fact]
        public async Task Create_Valid_ReturnsCreated()
        {
            // Arrange
            var req = new CreatePopsicleRequest("newtype", "Newtype Orange", "Orange", 70, 25, false, 2.25f);

            // Act
            var result = await _controller.Create(req, CancellationToken.None);

            // Assert
            var created = Assert.IsType<CreatedAtActionResult>(result.Result);
            var vm = Assert.IsType<PopsicleViewModel>(created.Value);
            Assert.Equal("newtype", vm.Type);
            Assert.Equal("Orange", vm.Flavor);
            Assert.Equal(2.25f, vm.Price);
            Assert.Equal(25, vm.Quantity);
        }

        [Fact]
        public async Task Replace_Found_ReturnsOk()
        {
            // Arrange
            var req = new ReplacePopsicleRequest("classic", "Classic Cherry Updated", "Cherry-Updated", 81, 111, DateTime.UtcNow, false, 3.10f);

            // Act
            var result = await _controller.Replace(_repo.firstRowId, req, CancellationToken.None);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var vm = Assert.IsType<PopsicleViewModel>(ok.Value);
            Assert.Equal("Cherry-Updated", vm.Flavor);
            Assert.Equal(81, vm.Calories);
            Assert.Equal(111, vm.Quantity);
        }

        [Fact]
        public async Task Update_Partial_ReturnsOk()
        {
            // Arrange
            var req = new UpdatePopsicleRequest(null, "Classic Cherry Renamed", "Cherry-Renamed", null, 222, null, 2.99f);

            // Act
            var result = await _controller.Update(_repo.firstRowId, req, CancellationToken.None);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var vm = Assert.IsType<PopsicleViewModel>(ok.Value);
            Assert.Equal("Cherry-Renamed", vm.Flavor);
            Assert.Equal(222, vm.Quantity);
        }

        [Fact]
        public async Task Delete_Found_ReturnsNoContent()
        {
            // Arrange
            var id = _repo.firstRowId;

            // Act
            var result = await _controller.Delete(id, CancellationToken.None);

            // Assert
            Assert.IsType<NoContentResult>(result);
            var deleted = await _repo.GetByIdAsync(id, showDeleted: true);
            Assert.True(deleted!.IsDeleted);
        }

        [Fact]
        public async Task BulkCreate_Valid_ReturnsCreatedResult()
        {
            // Arrange
            var req = new BulkCreatePopsiclesRequest(new List<CreatePopsicleRequest>
            {
                new("Expensive","Rich Man","Lemon",60,10,false,1.80f),
                new("Poor","Working Class","Grape",70,5,true,2.40f)
            });

            // Act
            var result = await _controller.BulkCreate(req, CancellationToken.None);

            // Assert
            var created = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(201, created.StatusCode);
            var payload = Assert.IsType<BulkCreateResult<PopsicleViewModel>>(created.Value);
            Assert.Equal(2, payload.Created.Count);
            Assert.All(payload.Created, c => Assert.True(c.Quantity >= 0));
        }

        [Fact]
        public async Task BulkUpdate_Valid_MixedIds_ReturnsOkResult()
        {
            // Arrange
            var exists = _repo.firstRowId;
            var missing = Guid.NewGuid();
            var req = new BulkUpdatePopsiclesRequest(new List<BulkUpdatePopsicleItem>
            {
                new(exists, null, "Cherry-Bulk", "Cherry", null, null, 333, null),
                new(missing, "ghost", "Ghost", "Ghost Pepper", 10, null, 1, false)
            });

            // Act
            var result = await _controller.BulkUpdate(req, CancellationToken.None);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var payload = Assert.IsType<BulkUpdateResult<PopsicleViewModel>>(ok.Value);
            Assert.Single(payload.Updated);
            Assert.Equal("Cherry", payload.Updated[0].Flavor);
            Assert.Equal(333, payload.Updated[0].Quantity);
            Assert.Contains(missing, payload.NotFoundIds);
        }

        [Fact]
        public async Task Create_ComputesDerivedFields()
        {
            // Arrange
            var req = new CreatePopsicleRequest("derived", "Blue Diver", "Blueberry", 85, 15, false, 2.10f);

            // Act
            var result = await _controller.Create(req, CancellationToken.None);

            // Assert
            var created = Assert.IsType<CreatedAtActionResult>(result.Result);
            var vm = Assert.IsType<PopsicleViewModel>(created.Value);
            Assert.Equal("Blueberry (derived)", vm.DisplayName);
        }

        [Fact]
        public async Task Create_Assigns_DefaultBrandId()
        {
            // Arrange
            var req = new CreatePopsicleRequest("brandtest", "Brand Test", "Lime", 60, 5, true, 1.50f);

            // Act
            var result = await _controller.Create(req, CancellationToken.None);

            // Assert
            var created = Assert.IsType<CreatedAtActionResult>(result.Result);
            var vm = Assert.IsType<PopsicleViewModel>(created.Value);
            var entity = await _repo.GetByIdAsync(vm.Id, showDeleted: true);
            Assert.NotEqual(Guid.Empty, entity!.BrandId);
        }

        [Fact]
        public async Task Create_InvalidModel_RethrowsValidationFailedException()
        {
            // Arrange
            var throwingService = new ThrowingCreateService();
            var controller = new PopsicleController(throwingService);

            var req = new CreatePopsicleRequest(
                "",        // invalid (Required + MinLength)
                "A",       // invalid (MinLength)
                "",        // invalid
                0,         // invalid (Range 1-500)
                -1,        // invalid (Range 0-1000)
                false,
                -5f);      // invalid (Range 0-1000)

            AddModelErrors(controller, req); // simulate model binding validation

            // Act / Assert
            var ex = await Assert.ThrowsAsync<ValidationFailedException>(() => controller.Create(req, CancellationToken.None));
            Assert.Contains("Type", string.Join(";", ex.Errors), StringComparison.OrdinalIgnoreCase);
            Assert.Contains("Calories", string.Join(";", ex.Errors), StringComparison.OrdinalIgnoreCase);
        }

        private void AddModelErrors(ControllerBase controller, object request)
        {
            var context = new ValidationContext(request);
            var results = new List<ValidationResult>();
            if (!Validator.TryValidateObject(request, context, results, true))
            {
                foreach (var r in results)
                    controller.ModelState.AddModelError(r.MemberNames.FirstOrDefault() ?? "", r.ErrorMessage ?? "Validation error");
            }
        }
    }

    public class PopsicleModelTests
    {
        [Fact]
        public void Constructor_InvalidCalories_ThrowsValidationException()
        {
            // Arrange
            var id = Guid.NewGuid();

            // Act
            var act = () => new Popsicle(id, "type", "Name", "Flavor", 0, 10, false, price: 1.00f);

            // Assert
            var ex = Assert.Throws<ValidationException>(act);
            Assert.Contains("Positive", ex.Message, StringComparison.OrdinalIgnoreCase);
        }
    }

    internal class ThrowingCreateService : IPopsicleAppService
    {
        public Task<PopsicleViewModel> CreateAsync(CreatePopsicleRequest request, CancellationToken ct = default)
            => throw new ValidationFailedException(new[] { "Type must be at least 2 characters.", "Calories must be between 1 and 500." });

        public Task<PopsicleViewModel?> GetByIdAsync(Guid id, bool showDeleted, CancellationToken ct = default) => Task.FromResult<PopsicleViewModel?>(null);
        public Task<IList<PopsicleViewModel>> SearchAsync(string? typeContains, string? flavorContains, bool? isSeasonal, bool showDeleted, CancellationToken ct = default)
            => Task.FromResult<IList<PopsicleViewModel>>(new List<PopsicleViewModel>());
        public Task<(IList<PopsicleViewModel> Items, int TotalCount)> SearchPagedAsync(PopsicleFilter filter, int pageNumber, int pageSize, CancellationToken ct = default)
            => Task.FromResult<(IList<PopsicleViewModel>, int)>((new List<PopsicleViewModel>(), 0));
        public Task<PopsicleViewModel?> ReplaceAsync(Guid id, ReplacePopsicleRequest request, CancellationToken ct = default) => Task.FromResult<PopsicleViewModel?>(null);
        public Task<PopsicleViewModel?> UpdateAsync(Guid id, UpdatePopsicleRequest request, CancellationToken ct = default) => Task.FromResult<PopsicleViewModel?>(null);
        public Task<bool> SoftDeleteAsync(Guid id, CancellationToken ct = default) => Task.FromResult(false);
        public Task<bool> HardDeleteAsync(Guid id, CancellationToken ct = default) => Task.FromResult(false);
        public Task<IList<PopsicleViewModel>> BulkCreateAsync(BulkCreatePopsiclesRequest request, CancellationToken ct = default)
            => Task.FromResult<IList<PopsicleViewModel>>(new List<PopsicleViewModel>());
        public Task<(IList<PopsicleViewModel> Updated, IList<Guid> NotFoundIds)> BulkUpdateAsync(BulkUpdatePopsiclesRequest request, CancellationToken ct = default)
            => Task.FromResult<(IList<PopsicleViewModel>, IList<Guid>)>((new List<PopsicleViewModel>(), new List<Guid>()));
        public Task<(IList<Guid> DeletedIds, IList<Guid> NotFoundIds)> BulkSoftDeleteAsync(BulkDeletePopsiclesRequest request, CancellationToken ct = default)
            => Task.FromResult<(IList<Guid>, IList<Guid>)>((new List<Guid>(), new List<Guid>()));
        public Task<(IList<Guid> DeletedIds, IList<Guid> NotFoundIds)> BulkHardDeleteAsync(BulkDeletePopsiclesRequest request, CancellationToken ct = default)
            => Task.FromResult<(IList<Guid>, IList<Guid>)>((new List<Guid>(), new List<Guid>()));
    }
}