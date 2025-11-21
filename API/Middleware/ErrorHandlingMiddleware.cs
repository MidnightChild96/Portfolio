using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PopsicleFactoryAPI.Domain.Errors;
using PopsicleFactoryAPI.API.Constants;

namespace PopsicleFactoryAPI.API.Middleware;

public class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorHandlingMiddleware> _logger;

    public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task Invoke(HttpContext context)
    {
        using (_logger.BeginScope(new Dictionary<string, object?>
        {
            [ApiConstants.ActivityScopeKeys.TraceId] = context.TraceIdentifier,
            [ApiConstants.ActivityScopeKeys.Path] = context.Request.Path.Value
        }))
        {
            try
            {
                await _next(context);
            }
            catch (OperationCanceledException)
            {
                if (!context.Response.HasStarted)
                    context.Response.StatusCode = StatusCodes.Status499ClientClosedRequest;
            }
            catch (DomainException dex)
            {
                _logger.LogInformation(dex, ApiConstants.LogMessages.DomainExceptionTemplate, dex.ErrorCode);
                if (context.Response.HasStarted) return;
                var (status, details) = MapDomainException(dex, context);
                await WriteProblemAsync(context, details, status);
            }
            catch (DbUpdateConcurrencyException ex)
            {
                _logger.LogWarning(ex, ApiConstants.LogMessages.ConcurrencyConflict);
                if (!context.Response.HasStarted)
                {
                    var probDet = CreateProblem(ApiConstants.ProblemTitles.ConcurrencyConflict, 409, ApiConstants.ErrorCodes.ConcurrencyConflict, context);
                    await WriteProblemAsync(context, probDet, 409);
                }
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, ApiConstants.LogMessages.DbUpdateFailure);
                if (!context.Response.HasStarted)
                {
                    var probDet = CreateProblem(ApiConstants.ProblemTitles.PersistenceFailure, 500, ApiConstants.ErrorCodes.DbUpdateFailure, context);
                    await WriteProblemAsync(context, probDet, 500);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ApiConstants.LogMessages.UnhandledException);
                if (!context.Response.HasStarted)
                {
                    var probDet = CreateProblem(ApiConstants.ProblemTitles.UnexpectedError, 500, ApiConstants.ErrorCodes.Unhandled, context);
                    await WriteProblemAsync(context, probDet, 500);
                }
            }
        }
    }

    private static (int Status, ProblemDetails Details) MapDomainException(DomainException ex, HttpContext ctx)
    {
        return ex switch
        {
            EntityNotFoundException enf => (404, CreateProblem(ex.Message, 404, ex.ErrorCode, ctx,
                extensions: new Dictionary<string, object?>
                {
                    [ApiConstants.ProblemDetailsExtensions.Entity] = enf.Entity,
                    [ApiConstants.ProblemDetailsExtensions.Id] = enf.Id
                })),
            ValidationFailedException v => (400, CreateProblem(ex.Message, 400, ex.ErrorCode, ctx,
                extensions: new Dictionary<string, object?>
                {
                    [ApiConstants.ProblemDetailsExtensions.Errors] = v.Errors
                })),
            DomainRuleViolationException drv => (422, CreateProblem(ex.Message, 422, ex.ErrorCode, ctx)),
            _ => (400, CreateProblem(ex.Message, 400, ex.ErrorCode, ctx))
        };
    }

    private static ProblemDetails CreateProblem(
        string title,
        int status,
        string code,
        HttpContext ctx,
        IDictionary<string, object?>? extensions = null)
    {
        var pd = new ProblemDetails
        {
            Title = title,
            Status = status,
            Type = $"{ApiConstants.Urls.HttpStatusBase}{status}",
            Instance = ctx.Request.Path,
            Detail = null
        };
        pd.Extensions[ApiConstants.ProblemDetailsExtensions.Code] = code;
        pd.Extensions[ApiConstants.ProblemDetailsExtensions.TraceId] = ctx.TraceIdentifier;

        if (extensions != null)
        {
            foreach (var kv in extensions)
                pd.Extensions[kv.Key] = kv.Value;
        }
        return pd;
    }

    private static async Task WriteProblemAsync(HttpContext context, ProblemDetails details, int status)
    {
        context.Response.ContentType = ApiConstants.ContentTypes.ProblemJson;
        context.Response.StatusCode = status;
        await context.Response.WriteAsJsonAsync(details);
    }
}