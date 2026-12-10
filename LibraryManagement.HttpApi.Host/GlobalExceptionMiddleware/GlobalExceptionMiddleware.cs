using FluentValidation;
using LibraryManagement.Application.Contracts.ApiResults;
using LibraryManagement.Domain.Shared;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Text.Json;

public class GlobalExceptionMiddleware
{
    private static readonly HashSet<string> NotFoundErrorCodes = new(StringComparer.OrdinalIgnoreCase)
    {
        LibraryDomainErrorCodes.UserNotFound,
        LibraryDomainErrorCodes.BookNotFound,
        LibraryDomainErrorCodes.MembershipNotFound,
        LibraryDomainErrorCodes.FineNotExist,
        LibraryDomainErrorCodes.BorrowRecordNotFound
        // Book, Borrow ve Fine modülleri eklendiğinde ilgili NotFound sabitleri buraya eklenir.
    };

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;
    private readonly IHostEnvironment _env;

    public GlobalExceptionMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionMiddleware> logger,
        IHostEnvironment env)
    {
        _next = next;
        _logger = logger;
        _env = env;
    }

    public async Task InvokeAsync(HttpContext context, IErrorMessageProvider messageProvider)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex, messageProvider);
        }
    }

    private async Task HandleExceptionAsync(
        HttpContext context,
        Exception exception,
        IErrorMessageProvider messageProvider)
    {
        context.Response.ContentType = "application/json";

        int statusCode;
        object responseBody;

        switch (exception)
        {
            case BusinessException businessEx:
                {
                    var code = string.IsNullOrWhiteSpace(businessEx.Code)
                        ? "Library.Error:00000"
                        : businessEx.Code;

                    statusCode = NotFoundErrorCodes.Contains(code)
                        ? StatusCodes.Status404NotFound
                        : StatusCodes.Status400BadRequest;

                    _logger.LogWarning(businessEx, "BusinessException yakalandı. Kod: {Code}", code);

                    responseBody = new ApiResult
                    {
                        Success = false,
                        Code = code,
                        Message = messageProvider.GetMessage(code, businessEx.Message)
                    };
                    break;
                }

            case ValidationException validationEx:
                {
                    statusCode = StatusCodes.Status400BadRequest;
                    const string code = "ValidationError";

                    var errors = validationEx.Errors
                        .GroupBy(e => e.PropertyName)
                        .ToDictionary(
                            g => g.Key,
                            g => g.Select(e => e.ErrorMessage).Distinct().ToArray()
                        );

                    _logger.LogWarning(validationEx, "ValidationException yakalandı.");

                    responseBody = new ApiResults<Dictionary<string, string[]>>
                    {
                        Success = false,
                        Code = code,
                        Message = messageProvider.GetMessage(code, "Girilen veriler geçersiz."),
                        Data = errors
                    };
                    break;
                }

            case UnauthorizedAccessException unauthorizedEx:
                {
                    statusCode = StatusCodes.Status401Unauthorized;
                    const string code = "Unauthorized";

                    _logger.LogWarning(unauthorizedEx, "UnauthorizedAccessException yakalandı.");

                    responseBody = new ApiResult
                    {
                        Success = false,
                        Code = code,
                        Message = messageProvider.GetMessage(code, "Bu işlem için yetkiniz yok.")
                    };
                    break;
                }

            default:
                {
                    statusCode = StatusCodes.Status500InternalServerError;
                    const string code = "InternalServerError";

                    _logger.LogError(exception, "Beklenmeyen hata oluştu.");

                    responseBody = _env.IsDevelopment()
                        ? new
                        {
                            success = false,
                            code,
                            message = messageProvider.GetMessage(code, "Beklenmeyen bir hata oluştu."),
                            detail = exception.Message,
                            stackTrace = exception.StackTrace
                        }
                        : (object)new
                        {
                            success = false,
                            code,
                            message = messageProvider.GetMessage(code, "Beklenmeyen bir hata oluştu.")
                        };
                    break;
                }
        }

        context.Response.StatusCode = statusCode;
        await context.Response.WriteAsync(JsonSerializer.Serialize(responseBody, JsonOptions));
    }
}