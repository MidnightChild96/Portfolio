using System.ComponentModel.DataAnnotations;

namespace PopsicleFactoryAPI.Domain.Models
{
    public class Brand(
        Guid id,
        string name,
        string country,
        int establishedYear,
        bool isDeleted = false
        )
    {
        public Guid Id { get; set; } = id;
        public string Name { get; set; } = ValidateRequired(name, nameof(name));
        public string Country { get; set; } = ValidateRequired(country, nameof(country));
        public int EstablishedYear { get; set; } = establishedYear;
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public bool IsDeleted { get; set; } = isDeleted;
        public ICollection<Popsicle> Popsicles { get; set; } = new List<Popsicle>();

        public Brand Replace(string name, string country, int establishedYear, DateTime createdDate, bool isDeleted)
        {
            Name = ValidateRequired(name, nameof(name));
            Country = ValidateRequired(country, nameof(country));
            EstablishedYear = establishedYear;
            CreatedDate = createdDate;
            IsDeleted = isDeleted;

            return this;
        }

        public Brand Update(string name)
        {
            if (name != null) Name = ValidateRequired(name, nameof(name));

            return this;
        }

        private static string ValidateRequired(string value, string paramName)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ValidationException($"{paramName} is required.");
            return value.Trim();
        }
    }
}
