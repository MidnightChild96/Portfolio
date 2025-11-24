namespace PopsicleFactoryAPI.Domain.Constants;

public static class DomainConstants
{
    public static class ErrorCodes
    {
        public const string NotFound = "not_found";
        public const string ValidationFailed = "validation_failed";
        public const string DomainRuleViolation = "domain_rule_violation";
    }

    public static class ValidationMessages
    {
        public const string MinCaloriesNegative = "MinCalories cannot be negative.";
        public const string MaxCaloriesNegative = "MaxCalories cannot be negative.";
        public const string MinGreaterThanMax = "MinCalories cannot be greater than MaxCalories.";
        public const string NegativeQuantity = "Quantity cannot be negative.";
        public const string PositiveCalories = "Calories must be positive.";
        public const string PositivePrice = "Price must be positive.";
        public const string PositiveQuantity = "Quantity must be positive.";

    }
}