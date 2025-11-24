using Microsoft.AspNetCore.Mvc;
using Asp.Versioning;
using PopsicleFactoryAPI.Application.DTOs;
using PopsicleFactoryAPI.Application.Services;
using PopsicleFactoryAPI.Application.ViewModels;
using PopsicleFactoryAPI.Domain.Filters;
using System.ComponentModel.DataAnnotations;
using PopsicleFactoryAPI.API.Constants;
using System.Linq;

namespace PopsicleFactoryAPI.API.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/brands")]
public class BrandController(IBrandAppService service) : ControllerBase
{
    private readonly IBrandAppService _service = service;

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(BrandViewModel), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BrandViewModel>> GetById(Guid id, [FromQuery] bool showDeleted = false, CancellationToken ct = default)
    {
        var brand = await _service.GetByIdAsync(id, showDeleted, ct);
        return brand == null ? NotFound() : Ok(brand);
    }

    [HttpGet]
    [ProducesResponseType(typeof(IList<BrandViewModel>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IList<BrandViewModel>>> Search(
        [FromQuery] string? nameContains,
        [FromQuery] string? countryContains,
        [FromQuery] int? establishedYear,
        [FromQuery] bool showDeleted = false,
        CancellationToken ct = default)
    {
        var items = await _service.SearchAsync(nameContains, countryContains, establishedYear, showDeleted, ct);
        return Ok(items);
    }

    [HttpGet("paged")]
    [ProducesResponseType(typeof(PaginatedResult<BrandViewModel>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PaginatedResult<BrandViewModel>>> SearchPaged(
        [FromQuery] string? nameContains,
        [FromQuery] string? countryContains,
        [FromQuery] int? establishedYear,
        [FromQuery] bool includeDeleted = false,
        [FromQuery, Range(1, int.MaxValue)] int pageNumber = 1,
        [FromQuery, Range(1, 500)] int pageSize = 20,
        CancellationToken ct = default)
    {
        var filter = new BrandFilter
        {
            NameContains = nameContains,
            CountryContains = countryContains,
            EstablishedYear = establishedYear,
            IncludeDeleted = includeDeleted
        };

        var (items, total) = await _service.SearchPagedAsync(filter, pageNumber, pageSize, ct);
        var totalPages = total == 0 ? 0 : (int)Math.Ceiling(total / (double)pageSize);
        return Ok(new PaginatedResult<BrandViewModel>(items, pageNumber, pageSize, total, totalPages));
    }

    [HttpPost]
    [ProducesResponseType(typeof(BrandViewModel), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<BrandViewModel>> Create([FromBody] BrandRequests.CreateBrandRequest request, CancellationToken ct = default)
    {
        try
        {
            var created = await _service.CreateAsync(request, ct);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (ValidationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return ValidationProblem(ModelState);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(BrandViewModel), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<BrandViewModel>> Replace(Guid id, [FromBody] BrandRequests.ReplaceBrandRequest request, CancellationToken ct = default)
    {
        try
        {
            var updated = await _service.ReplaceAsync(id, request, ct);
            return updated == null ? NotFound() : Ok(updated);
        }
        catch (ValidationException ex)
        {
            throw ex;
        }
        catch(Exception ex)
        {
            throw ex;
        }
    }

    [HttpPatch("{id:guid}")]
    [ProducesResponseType(typeof(BrandViewModel), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<BrandViewModel>> Update(Guid id, [FromBody] BrandRequests.UpdateBrandRequest request, CancellationToken ct = default)
    {
        try
        {
            var updated = await _service.UpdateAsync(id, request, ct);

            return updated == null ? NotFound() : Ok(updated);
        }

        catch (ValidationException ex)
        {
            throw ex;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(typeof(void), StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SoftDelete(Guid id, CancellationToken ct = default)
    {
        var deleted = await _service.SoftDeleteAsync(id, ct);
        return deleted ? NoContent() : NotFound();
    }

    [HttpDelete("{id:guid}/hard")]
    [ProducesResponseType(typeof(void), StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> HardDelete(Guid id, CancellationToken ct = default)
    {
        try
        {
            var deleted = await _service.HardDeleteAsync(id, ct);
            return deleted ? NoContent() : NotFound();
        }
        catch(Exception ex)
        {             
            throw ex;
        }
    }
}