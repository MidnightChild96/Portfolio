using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace PopsicleFactoryAPI.Domain.Models
{
    public class Popsicle(Guid id,
                          string type,
                          string name,
                          string flavor,
                          int calories,
                          bool isSeasonal,
                          bool isDeleted = false,
                          float price = 0f)
    {
        [Key]
        public Guid Id { get; private set; } = id;
        public string Type { get; set; } = ValidateRequired(type, nameof(type));
        public string Name { get; set; } = ValidateRequired(name, nameof(name));
        public string Flavor { get; set; } = ValidateRequired(flavor, nameof(flavor));
        public int Calories { get; set; } = ValidateCalories(calories);
        public bool IsSeasonal { get; set; } = isSeasonal;
        public bool IsDeleted { get; set; } = isDeleted;
        public float Price { get; set; } = ValidatePrice(price);
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public Popsicle Replace(string type, string name, string flavor, int calories, bool isSeasonal, float price)
        {
            Type = ValidateRequired(type, nameof(type));
            Name = ValidateRequired(name, nameof(name));
            Flavor = ValidateRequired(flavor, nameof(flavor));
            Calories = ValidateCalories(calories);
            IsSeasonal = isSeasonal;
            Price = ValidatePrice(price);
            return this;
        }

        public Popsicle Update(string? type = null,
                               string? name = null,
                               string? flavor = null,
                               int? calories = null,
                               bool? isSeasonal = null,
                               float? price = null)
        {
            if (type != null) Type = ValidateRequired(type, nameof(type));
            if (name != null) Name = ValidateRequired(name, nameof(name));
            if (flavor != null) Flavor = ValidateRequired(flavor, nameof(flavor));
            if (calories != null) Calories = ValidateCalories(calories.Value);
            if (isSeasonal != null) IsSeasonal = isSeasonal.Value;
            if (price != null) Price = ValidatePrice(price.Value);
            return this;
        }

        private static string ValidateRequired(string value, string paramName)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ValidationException($"{paramName} is required.");
            return value.Trim();
        }

        private static int ValidateCalories(int calories)
        {
            if (calories <= 0)
                throw new ValidationException("Calories must be positive.");
            return calories;
        }

        private static float ValidatePrice(float price)
        {
            if (price < 0)
                throw new ValidationException("Price must be non-negative.");
            return (float)Math.Round(price, 2);
        }
    }
}
