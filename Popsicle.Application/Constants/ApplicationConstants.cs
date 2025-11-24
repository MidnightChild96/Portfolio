namespace PopsicleFactoryAPI.Application.Constants;

public static class ApplicationConstants
{
    public static class ViewModel
    {
        public const string DisplayNameFormat = "{0} ({1})";

        public static class CalorieCategories
        {
            public const string Light = "light";
            public const string Regular = "regular";
            public const string Indulgent = "indulgent";
        }

        public static class SeasonalStatuses
        {
            public const string Seasonal = "Seasonal";
            public const string YearRound = "Year-Round";
        }
    }

    public static class Validation
    {
        public const string TypeRequired = "Type required";
        public const string FlavorRequired = "Flavor required";
        public const string CaloriesPositive = "Calories must be positive.";
        public const string PriceNonNegative = "Price must be non-negative.";
        public const string NameRequired = "Name required";
        public const string NegativeQuantity = "Quantity cannot be negative.";
    }
}