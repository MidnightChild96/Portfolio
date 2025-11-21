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

namespace API.UnitTests
{
    public class TestPopsicleRepository : IPopsicleRepository
    {
        private readonly ConcurrentDictionary<Guid, Popsicle> _data = new();
        public Guid firstRowId { get; }

        public TestPopsicleRepository()
        {
            firstRowId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
            Seed(new Popsicle(firstRowId, "classic", "Classic Cherry", "Cherry", 80, false, price: 2.00f));
            Seed(new Popsicle(Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "summer", "Hot Mango", "Mango", 95, true, price: 2.75f));
            Seed(new Popsicle(Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc"), "tropical", "Pineapple Galore", "Pineapple", 90, true, price: 2.60f));
            Seed(new Popsicle(Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd"), "berry", "StrawVery", "Strawberry", 85, false, price: 2.25f));
            Seed(new Popsicle(Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"), "citrus", "Orange You Glad", "Orange", 70, false, price: 1.95f));
            Seed(new Popsicle(Guid.Parse("ffffffff-ffff-ffff-ffff-ffffffffffff"), "green", "Lemon or Lime", "Lime", 65, true, price: 1.90f));
        }

        private void Seed(Popsicle popsicle) => _data[popsicle.Id] = popsicle;

        public Task<Popsicle?> GetByIdAsync(Guid id, bool showDeleted = false, CancellationToken ct = default)
            => Task.FromResult(_data.TryGetValue(id, out var popsicle) ? popsicle : null);

        public Task<Popsicle?> GetByTypeAsync(string type, bool showDeleted = false, CancellationToken ct = default)
            => Task.FromResult(_data.Values.FirstOrDefault(pops => pops.Type.Equals(type, StringComparison.OrdinalIgnoreCase)));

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

        public Task<(IList<Popsicle> Items, int TotalCount)> SearchPagedAsync(PopsicleFilter filter, int pageNumber, int pageSize, bool showDeleted, CancellationToken ct = default)
        {
            IEnumerable<Popsicle> query = _data.Values;
            if (!showDeleted)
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
                _data[id] = new Popsicle(
                    popsicle.Id,
                    popsicle.Type,
                    popsicle.Name,
                    popsicle.Flavor,
                    popsicle.Calories, popsicle.IsSeasonal,
                    isDeleted: true, 
                    price: popsicle.Price);

                return Task.FromResult(true);
            }
            return Task.FromResult(false);
        }

        public Task<(IList<Guid> DeletedIds, IList<Guid> NotFoundIds)> BulkDeleteAsync(
            IEnumerable<Guid> ids,
            CancellationToken ct = default)
        {
            var deleted = new List<Guid>();
            var nf = new List<Guid>();
            foreach (var id in ids)
            {
                if (_data.TryGetValue(id, out var p) && !p.IsDeleted)
                {
                    _data[id] = new Popsicle(p.Id, p.Type, p.Name, p.Flavor, p.Calories, p.IsSeasonal, isDeleted: true, price: p.Price);
                    deleted.Add(id);
                }
                else nf.Add(id);
            }
            return Task.FromResult<(IList<Guid>, IList<Guid>)>((deleted, nf));
        }

        public Task<(IList<Guid> DeletedIds, IList<Guid> NotFoundIds)> BulkHardDeleteAsync(
            IEnumerable<Guid> ids, 
            CancellationToken ct = default)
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
            foreach (var popsicle in popsicleList) _data[popsicle.Id] = popsicle;
            return Task.FromResult<IList<Popsicle>>(popsicleList);
        }

        public Task<(IList<Popsicle> Updated, IList<Guid> NotFoundIds)> BulkUpdateAsync(
            IEnumerable<(Guid Id, Action<Popsicle> Mutator)> updates,
            CancellationToken ct = default)
        {
            var popsicleList = new List<Popsicle>();
            var notFound = new List<Guid>();
            foreach (var (id, mutator) in updates)
            {
                if (_data.TryGetValue(id, out var popsicle) && !popsicle.IsDeleted)
                {
                    mutator(popsicle);
                    popsicleList.Add(p);
                }
                else notFound.Add(id);
            }
            return Task.FromResult<(IList<Popsicle>, IList<Guid>)>((popsicleList, notFound));
        }

        public Task<bool> HardDeleteAsync(Guid id, CancellationToken ct = default) => Task.FromResult(_data.TryRemove(id, out _));
    }

    public class TestPopsicleFactory : IPopsicleFactory
    {
        public Popsicle Create(string type, string name, string flavor, int calories, bool isSeasonal, float price)
            => new(Guid.NewGuid(), type.Trim(), name.Trim(), flavor.Trim(), calories, isSeasonal, price: price);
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
            var popsicleVM = Assert.IsType<PopsicleViewModel>(ok.Value);
            Assert.Equal("classic", popsicleVM.Type);
            Assert.Equal("Cherry", popsicleVM.Flavor);
        }

        [Fact]
        public async Task GetById_NotFound_ThrowsEntityNotFound()
        {
            // Arrange
            var id = Guid.NewGuid();

            // Act & Assert
            await Assert.ThrowsAsync<EntityNotFoundException>(() =>
                _controller.GetById(id, CancellationToken.None));
        }

        [Fact]
        public async Task GetByType_Found_ReturnsOk()
        {
            // Arrange
            var type = "summer";

            // Act
            var result = await _controller.GetByType(type, CancellationToken.None);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var popsicleVM = Assert.IsType<PopsicleViewModel>(ok.Value);
            Assert.Equal("Mango", popsicleVM.Flavor);
            Assert.Equal("summer", popsicleVM.Type);
        }

        [Fact]
        public async Task GetByType_Invalid_ThrowsValidationFailed()
        {
            // Arrange
            var type = "   ";

            // Act & Assert
            await Assert.ThrowsAsync<ValidationFailedException>(() =>
                _controller.GetByType(type, CancellationToken.None));
        }

        [Fact]
        public async Task Search_FilterByFlavor_ReturnsMatching()
        {
            // Arrange
            var req = new SearchPopsiclesRequest(null, "Mango", null, null, null, 1, 10);

            // Act
            var result = await _controller.Search(req, CancellationToken.None);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var popsicles = Assert.IsAssignableFrom<IEnumerable<PopsicleViewModel>>(ok.Value);
            Assert.True(popsicles.Any());
            Assert.All(popsicles, popsicle => Assert.Contains("Mango", popsicle.Flavor, StringComparison.OrdinalIgnoreCase));
        }

        [Fact]
        public async Task SearchPaged_Pagination_Works()
        {
            // Arrange
            int pageSize = 2;

            // Act
            var page1 = await _controller.SearchPaged(null, null, null, null, null, 1, pageSize, false, CancellationToken.None);
            var page2 = await _controller.SearchPaged(null, null, null, null, null, 2, pageSize, false, CancellationToken.None);

            // Assert
            var ok1 = Assert.IsType<OkObjectResult>(page1.Result);
            var pr1 = Assert.IsType<PaginatedResult<PopsicleViewModel>>(ok1.Value);
            Assert.Equal(pageSize, pr1.Items.Count);

            var ok2 = Assert.IsType<OkObjectResult>(page2.Result);
            var pr2 = Assert.IsType<PaginatedResult<PopsicleViewModel>>(ok2.Value);
            Assert.Equal(pageSize, pr2.Items.Count);
            Assert.NotEqual(pr1.Items.First().Id, pr2.Items.First().Id);
        }

        [Fact]
        public async Task SearchPaged_InvalidRange_ThrowsValidationFailed()
        {
            // Arrange
            int? minCalories = 100;
            int? maxCalories = 90;

            // Act & Assert
            await Assert.ThrowsAsync<ValidationFailedException>(() =>
                _controller.SearchPaged(null, null, null, minCalories, maxCalories, 1, 10, false, CancellationToken.None));
        }

        [Fact]
        public async Task Create_Valid_ReturnsCreated()
        {
            // Arrange
            var req = new CreatePopsicleRequest("newtype", "Newtype Orange", "Orange", 70, false, 2.25f);

            // Act
            var result = await _controller.Create(req, CancellationToken.None);

            // Assert
            var created = Assert.IsType<CreatedAtActionResult>(result.Result);
            var popsicleVM = Assert.IsType<PopsicleViewModel>(created.Value);
            Assert.Equal("newtype", popsicleVM.Type);
            Assert.Equal("Orange", popsicleVM.Flavor);
            Assert.Equal(2.25f, popsicleVM.Price);
            Assert.Equal("Newtype Orange", popsicleVM.Name);
        }

        [Fact]
        public async Task Create_InvalidModel_ThrowsValidationFailed()
        {
            // Arrange
            var req = new CreatePopsicleRequest("Type", "Name", "Orange", 0, false, -1f);
            AddModelErrors(req);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<ValidationException>(() =>
                _controller.Create(req, CancellationToken.None));
        }

        [Fact]
        public async Task Replace_Found_ReturnsOk()
        {
            // Arrange
            var replaceReq = new ReplacePopsicleRequest("classic", "Classic Cherry Updated", "Cherry-Updated", 81, false, 3.10f);

            // Act
            var result = await _controller.Replace(_repo.firstRowId, replaceReq, CancellationToken.None);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var popsicleVM = Assert.IsType<PopsicleViewModel>(ok.Value);
            Assert.Equal("Cherry-Updated", popsicleVM.Flavor);
            Assert.Equal(81, popsicleVM.Calories);
            Assert.Equal(3.10f, popsicleVM.Price);
            Assert.Equal("Classic Cherry Updated", popsicleVM.Name);
        }

        [Fact]
        public async Task Replace_NotFound_ThrowsEntityNotFound()
        {
            // Arrange
            var req = new ReplacePopsicleRequest("ghost", "Boo", "Ghost", 10, false, 1.00f);
            var id = Guid.NewGuid();

            // Act & Assert
            await Assert.ThrowsAsync<EntityNotFoundException>(() =>
                _controller.Replace(id, req, CancellationToken.None));
        }

        [Fact]
        public async Task Update_Partial_ReturnsOk()
        {
            // Arrange
            var updateReq = new UpdatePopsicleRequest(null, "Classic Cherry Renamed", "Cherry-Renamed", null, null, 2.99f);

            // Act
            var result = await _controller.Update(_repo.firstRowId, updateReq, CancellationToken.None);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var popsicleVM = Assert.IsType<PopsicleViewModel>(ok.Value);
            Assert.Equal("Cherry-Renamed", popsicleVM.Flavor);
            Assert.Equal("classic", popsicleVM.Type);
            Assert.Equal(2.99f, popsicleVM.Price);
            Assert.Equal("Classic Cherry Renamed", popsicleVM.Name);
        }

        [Fact]
        public async Task Update_NotFound_ThrowsEntityNotFound()
        {
            // Arrange
            var req = new UpdatePopsicleRequest("ghost", null, null, null, null, 1.11f);
            var id = Guid.NewGuid();

            // Act & Assert
            await Assert.ThrowsAsync<EntityNotFoundException>(() =>
                _controller.Update(id, req, CancellationToken.None));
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
        }

        [Fact]
        public async Task Delete_NotFound_ThrowsEntityNotFound()
        {
            // Arrange
            var id = Guid.NewGuid();

            // Act & Assert
            await Assert.ThrowsAsync<EntityNotFoundException>(() =>
                _controller.Delete(id, CancellationToken.None));
        }

        [Fact]
        public async Task BulkCreate_InvalidItems_ThrowsValidationFailed()
        {
            // Arrange
            var req = new BulkCreatePopsiclesRequest(new List<CreatePopsicleRequest>
            {
                new("oktype", "OkName", "OkFlavor", 50, false, 1.75f),
                new("Experimental", "Fat Boy", "Radioactive", 0, false, -5)
            });
            AddModelErrors(req.Items[1]);

            // Act & Assert
            await Assert.ThrowsAsync<ValidationException>(() =>
                _controller.BulkCreate(req, CancellationToken.None));
        }

        [Fact]
        public async Task BulkCreate_Valid_ReturnsCreatedResult()
        {
            // Arrange
            var req = new BulkCreatePopsiclesRequest(new List<CreatePopsicleRequest>
            {
                new("Expensive", "Rich Man", "Lemon",60,false,1.80f),
                new("Poor", "Working Class", "Grape",70,true,2.40f)
            });

            // Act
            var result = await _controller.BulkCreate(req, CancellationToken.None);

            // Assert
            var created = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(201, created.StatusCode);
            var payload = Assert.IsType<BulkCreateResult>(created.Value);
            Assert.Equal(2, payload.Created.Count);
            Assert.All(payload.Created, c => Assert.True(c.Price >= 0));
        }

        [Fact]
        public async Task BulkDelete_InvalidIds_ThrowsValidationFailed()
        {
            // Arrange
            var req = new BulkDeletePopsiclesRequest(new List<Guid>());
            AddModelErrors(req);

            // Act & Assert
            await Assert.ThrowsAsync<ValidationFailedException>(() =>
                _controller.BulkDelete(req, CancellationToken.None));
        }

        [Fact]
        public async Task BulkDelete_MixedIds_ReturnsResult()
        {
            // Arrange
            var existing = _repo.firstRowId;
            var missing = Guid.NewGuid();
            var req = new BulkDeletePopsiclesRequest(new List<Guid> { existing, missing });

            // Act
            var result = await _controller.BulkDelete(req, CancellationToken.None);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var payload = Assert.IsType<BulkDeleteResult>(ok.Value);
            Assert.Contains(existing, payload.DeletedIds);
            Assert.Contains(missing, payload.NotFoundIds);
        }

        [Fact]
        public async Task BulkUpdate_InvalidItems_ThrowsValidationFailed()
        {
            // Arrange
            var req = new BulkUpdatePopsiclesRequest([]);

            // Act & Assert
            await Assert.ThrowsAsync<ValidationFailedException>(() =>
                _controller.BulkUpdate(req, CancellationToken.None));
        }

        [Fact]
        public async Task BulkUpdate_Valid_MixedIds_ReturnsOkResult()
        {
            // Arrange
            var exists = _repo.firstRowId;
            var missing = Guid.NewGuid();
            var req = new BulkUpdatePopsiclesRequest(new List<BulkUpdatePopsicleItem>
            {
                new(exists, null, "Cherry-Bulk", "Cherry", null, null, null),
                new(missing, "ghost", "Ghost", "Ghost Pepper", 10, null, false)
            });

            // Act
            var result = await _controller.BulkUpdate(req, CancellationToken.None);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var payload = Assert.IsType<BulkUpdateResult>(ok.Value);
            Assert.Single(payload.Updated);
            Assert.Equal("Cherry", payload.Updated[0].Flavor);
            Assert.Contains(missing, payload.NotFoundIds);
        }

        [Fact]
        public async Task Create_ComputesDerivedFields()
        {
            // Arrange
            var req = new CreatePopsicleRequest("derived", "Blue Diver", "Blueberry", 85, false, 2.10f);

            // Act
            var result = await _controller.Create(req, CancellationToken.None);

            // Assert
            var created = Assert.IsType<CreatedAtActionResult>(result.Result);
            var vm = Assert.IsType<PopsicleViewModel>(created.Value);
            Assert.Equal("Blueberry (derived)", vm.DisplayName);
            Assert.Equal("regular", vm.CalorieCategory);
            Assert.Equal("Year-Round", vm.SeasonalStatus);
        }

        [Fact]
        public async Task SearchPaged_ShowDeletedFalse_ExcludesSoftDeleted()
        {
            // Arrange
            await _controller.Delete(_repo.firstRowId, CancellationToken.None);
            var filter = new PopsicleFilter();

            // Act
            var (items, total) = await _repo.SearchPagedAsync(filter, 1, 50, showDeleted: false, CancellationToken.None);

            // Assert
            Assert.DoesNotContain(items, pops => pops.Id == _repo.firstRowId);
            Assert.True(items.Count > 0);
        }

        [Fact]
        public async Task SearchPaged_ShowDeletedTrue_IncludesSoftDeleted()
        {
            // Arrange
            await _controller.Delete(_repo.firstRowId, CancellationToken.None);
            var filter = new PopsicleFilter();

            // Act
            var (items, total) = await _repo.SearchPagedAsync(filter, 1, 50, showDeleted: true, CancellationToken.None);

            // Assert
            Assert.Contains(items, pops => pops.Id == _repo.firstRowId && pops.IsDeleted);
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