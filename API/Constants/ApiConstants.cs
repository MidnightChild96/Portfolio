namespace PopsicleFactoryAPI.API.Constants;

public static class ApiConstants
{
    public static class Cors
    {
        public const string AllowEverythingPolicy = "AllowEverything";
    }

    public static class ErrorCodes
    {
        public const string ConcurrencyConflict = "concurrency_conflict";
        public const string DbUpdateFailure = "db_update_failure";
        public const string Unhandled = "unhandled";
    }

    public static class ProblemTitles
    {
        public const string ConcurrencyConflict = "Concurrency conflict.";
        public const string PersistenceFailure = "Persistence failure.";
        public const string UnexpectedError = "An unexpected error occurred.";
    }

    public static class LogMessages
    {
        public const string DomainExceptionTemplate = "Domain exception {Code}";
        public const string ConcurrencyConflict = "Concurrency conflict";
        public const string DbUpdateFailure = "Database update failure";
        public const string UnhandledException = "Unhandled exception";
    }

    public static class ProblemDetailsExtensions
    {
        public const string Code = "code";
        public const string TraceId = "traceId";
        public const string CorrelationId = "correlationId";
        public const string Entity = "entity";
        public const string Id = "id";
        public const string Errors = "errors";
    }

    public static class ContentTypes
    {
        public const string ProblemJson = "application/problem+json";
    }

    public static class ActivityScopeKeys
    {
        public const string TraceId = "TraceId";
        public const string Path = "Path";
    }

    public static class Urls
    {
        public const string HttpStatusBase = "https://httpstatuses.com/";
    }

    public static class Profiler
    {
        public const string RouteBasePath = "/profiler";

        public static class Steps
        {
            public const string GetById = "Repository:GetById";
            public const string GetByType = "Repository:GetByType";
            public const string Search = "Repository:Search";
            public const string SearchPaged = "Repository:SearchPaged";
            public const string Add = "Repository:Add";
            public const string Replace = "Repository:Replace";
            public const string Update = "Repository:Update";
            public const string Delete = "Repository:Delete";
            public const string BulkValidate = "Bulk:Validate";
            public const string BulkAdd = "Repository:BulkAdd";
            public const string BulkUpdate = "Repository:BulkUpdate";
            public const string BulkDelete = "Repository:BulkDelete";
        }
    }

    public static class ApiVersioning
    {
        public const string QueryParamName = "version";
        public const int DefaultMajor = 1;
        public const int DefaultMinor = 0;
        public const string APIRoute = "v{version:apiVersion}/API";
    }

    public static class Entities
    {
        public const string Popsicle = "Popsicle";
    }

    public static class Messages
    {
        public const string TypeRequired = "Type is required.";
        public const string PageParamsPositive = "PageNumber and PageSize must be positive.";
        public const string ItemsRequired = "Items are required.";
        public const string IdsRequired = "Ids are required.";
        public const string InvalidItemIndexesTemplate = "Invalid items at indexes: {0}";
        public const string Invalid = "Invalid Object";
    }
}