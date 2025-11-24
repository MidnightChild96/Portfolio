using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PopsicleFactoryAPI.Application.DTOs
{
    public class BrandRequests
    {
        public record CreateBrandRequest(
            [Required, MinLength(2), MaxLength(100)] string Name,
            [Required, MinLength(2), MaxLength(100)] string Country,
            [Required] int EstablishedYear);

        public record ReplaceBrandRequest(
            [Required, MinLength(2), MaxLength(100)] string Name,
            [Required, MinLength(2), MaxLength(100)] string Country,
            [Required] int EstablishedYear,
            [Required] DateTime CreatedDate,
            [Required] bool IsDeleted);

        public record UpdateBrandRequest(
            [MinLength(2), MaxLength(100)] string? Name,
            [MinLength(2), MaxLength(100)] string? Country,
            int? EstablishedYear,
            [Range(0, 1000)] int? Quantity,
            bool? IsDeleted);

        public record SearchBrandRequest(
            string? NameContains,
            string? CountryContains,
            int? EstablishedYear,
            int? IsDeleted,
            int PageNumber = 1,
            int PageSize = 20);
    }
}
