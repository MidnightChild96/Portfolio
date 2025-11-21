using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using PopsicleFactoryAPI.Domain.Filters;
using PopsicleFactoryAPI.Domain.Errors;
using StackExchange.Profiling;
using System.ComponentModel.DataAnnotations;
using PopsicleFactoryAPI.Application.ViewModels;
using PopsicleFactoryAPI.Application.DTOs;
using PopsicleFactoryAPI.Application.Services;
using PopsicleFactoryAPI.API.Constants;

namespace PopsicleFactoryAPI.API.Controllers
{
    [Route(ApiConstants.ApiVersioning.APIRoute)]
    [ApiController]
    [ApiVersion("1.0")]
    public class PopsicleController : ControllerBase
    {
        private readonly IPopsicleAppService _service;

        public PopsicleController(IPopsicleAppService service) => _service = service;

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(PopsicleViewModel), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PopsicleViewModel>> GetById(Guid id, CancellationToken ct, bool showDeleted = false)
        {
            using (MiniProfiler.Current.Step(ApiConstants.Profiler.Steps.GetById))
            {
                var popsicleVM = await _service.GetByIdAsync(id, showDeleted, ct);
                return popsicleVM == null ? throw new EntityNotFoundException(ApiConstants.Entities.Popsicle, id) : Ok(popsicleVM);
            }
        }

        [HttpGet("by-type/{type}")]
        [ProducesResponseType(typeof(PopsicleViewModel), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PopsicleViewModel>> GetByType(string type, CancellationToken ct, bool showDeleted = false)
        {
            if (string.IsNullOrWhiteSpace(type))
                throw new ValidationFailedException([ApiConstants.Messages.TypeRequired]);

            using (MiniProfiler.Current.Step(ApiConstants.Profiler.Steps.GetByType))
            {
                var popsicleVM = await _service.GetByTypeAsync(type, showDeleted, ct);
                return popsicleVM == null ?
                    throw new EntityNotFoundException(ApiConstants.Entities.Popsicle, Guid.Empty) 
                    : (ActionResult<PopsicleViewModel>)Ok(popsicleVM);
            }
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<PopsicleViewModel>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<PopsicleViewModel>>> Search(
            [FromQuery] SearchPopsiclesRequest req,
            CancellationToken ct, 
            bool showDeleted = false)
        {
            using (MiniProfiler.Current.Step(ApiConstants.Profiler.Steps.Search))
            {
                var results = await _service.SearchAsync(req.TypeContains, req.FlavorContains, req.IsSeasonal, showDeleted, ct);
                return Ok(results);
            }
        }

        [HttpGet("paged")]
        [ProducesResponseType(typeof(PaginatedResult<PopsicleViewModel>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PaginatedResult<PopsicleViewModel>>> SearchPaged(
            [FromQuery] string? typeContains,
            [FromQuery] string? flavorContains,
            [FromQuery] bool? isSeasonal,
            [FromQuery] int? minCalories,
            [FromQuery] int? maxCalories,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] bool showDeleted = false,
            CancellationToken ct = default)
        {
            if (pageNumber <= 0 || pageSize <= 0)
                throw new ValidationFailedException([ApiConstants.Messages.PageParamsPositive]);

            var filter = new PopsicleFilter
            {
                TypeContains = typeContains,
                FlavorContains = flavorContains,
                IsSeasonal = isSeasonal,
                MinCalories = minCalories,
                MaxCalories = maxCalories,
                IncludeDeleted = showDeleted
            };

            var validationErrors = filter.Validate().ToList();
            if (validationErrors.Count > 0)
                throw new ValidationFailedException(validationErrors);

            using (MiniProfiler.Current.Step(ApiConstants.Profiler.Steps.SearchPaged))
            {
                var (items, total) = await _service.SearchPagedAsync(filter, pageNumber, pageSize, showDeleted, ct);
                var totalPages = total == 0 ? 0 : (int)Math.Ceiling(total / (double)pageSize);
                return Ok(new PaginatedResult<PopsicleViewModel>(items, pageNumber, pageSize, total, totalPages));
            }
        }

        [HttpPost]
        [ProducesResponseType(typeof(PopsicleViewModel), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PopsicleViewModel>> Create([FromBody] CreatePopsicleRequest req, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                throw new ValidationFailedException(ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));

            try
            {
                using (MiniProfiler.Current.Step(ApiConstants.Profiler.Steps.Add))
                {
                    var popsicleVM = await _service.CreateAsync(req, ct);
                    return CreatedAtAction(nameof(GetById), new { id = popsicleVM.Id }, popsicleVM);
                }
            }
            catch (ValidationFailedException)
            {
                throw;
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(PopsicleViewModel), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PopsicleViewModel>> Replace(Guid id, [FromBody] ReplacePopsicleRequest req, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                throw new ValidationFailedException(ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));

            using (MiniProfiler.Current.Step(ApiConstants.Profiler.Steps.Replace))
            {
                var popsicleVM = await _service.ReplaceAsync(id, req, ct);
                return popsicleVM == null ? throw new EntityNotFoundException(ApiConstants.Entities.Popsicle, id) : Ok(popsicleVM);
            }
        }

        [HttpPatch("{id:guid}")]
        [ProducesResponseType(typeof(PopsicleViewModel), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PopsicleViewModel>> Update(Guid id, [FromBody] UpdatePopsicleRequest req, CancellationToken ct)
        {
            using (MiniProfiler.Current.Step(ApiConstants.Profiler.Steps.Update))
            {
                var popsicleVM = await _service.UpdateAsync(id, req, ct);
                return popsicleVM == null ? throw new EntityNotFoundException(ApiConstants.Entities.Popsicle, id) : Ok(popsicleVM);
            }
        }

        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        {
            using (MiniProfiler.Current.Step(ApiConstants.Profiler.Steps.Delete))
            {
                var deleted = await _service.SoftDeleteAsync(id, ct);
                if (!deleted) throw new EntityNotFoundException(ApiConstants.Entities.Popsicle, id);
                return NoContent();
            }
        }

        [HttpPost("BulkCreate")]
        [ProducesResponseType(typeof(BulkCreateResult), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<BulkCreateResult>> BulkCreate([FromBody] BulkCreatePopsiclesRequest req, CancellationToken ct)
        {
            using (MiniProfiler.Current.Step(ApiConstants.Profiler.Steps.BulkValidate))
            {
                var invalidPopsicleIds = new List<int>();
                for (int i = 0; i < req.Items.Count; i++)
                {
                    var item = req.Items[i];
                    var context = new ValidationContext(item);
                    var results = new List<ValidationResult>();
                    if (!Validator.TryValidateObject(item, context, results, true))
                        invalidPopsicleIds.Add(i);
                }
                if (invalidPopsicleIds.Count > 0)
                {
                    var message = string.Format(ApiConstants.Messages.InvalidItemIndexesTemplate, string.Join(",", invalidPopsicleIds));
                    throw new ValidationFailedException([message]);
                }
            }

            using (MiniProfiler.Current.Step(ApiConstants.Profiler.Steps.BulkAdd))
            {
                var created = await _service.BulkCreateAsync(req, ct);
                var payload = new BulkCreateResult(created);
                return StatusCode(StatusCodes.Status201Created, payload);
            }
        }

        [HttpPatch("BulkUpdate")]
        [ProducesResponseType(typeof(BulkUpdateResult), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<BulkUpdateResult>> BulkUpdate([FromBody] BulkUpdatePopsiclesRequest req, CancellationToken ct)
        {
            if (req.Items == null || req.Items.Count == 0)
                throw new ValidationFailedException([ApiConstants.Messages.ItemsRequired]);

            using (MiniProfiler.Current.Step(ApiConstants.Profiler.Steps.BulkUpdate))
            {
                var (updated, notFound) = await _service.BulkUpdateAsync(req, ct);
                var payload = new BulkUpdateResult(updated, notFound);
                return Ok(payload);
            }
        }

        [HttpDelete("BulkDelete")]
        [ProducesResponseType(typeof(BulkDeleteResult), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<BulkDeleteResult>> BulkDelete([FromBody] BulkDeletePopsiclesRequest req, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                throw new ValidationFailedException(ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));

            if (req.Ids == null || req.Ids.Count == 0)
                throw new ValidationFailedException([ApiConstants.Messages.IdsRequired]);

            using (MiniProfiler.Current.Step(ApiConstants.Profiler.Steps.BulkDelete))
            {
                var (deleted, notFound) = await _service.BulkSoftDeleteAsync(req, ct);
                return Ok(new BulkDeleteResult(deleted, notFound));
            }
        }
    }
}
