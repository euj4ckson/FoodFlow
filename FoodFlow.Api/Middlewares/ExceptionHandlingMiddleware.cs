using FoodFlow.Api.Common;
using FoodFlow.Application.Common;

namespace FoodFlow.Api.Middlewares;

public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (status, title, detail, errorCode) = exception switch
        {
            NotFoundException => (StatusCodes.Status404NotFound, "Recurso nao encontrado", exception.Message, ApiErrorCodes.NotFound),
            BusinessRuleException => (StatusCodes.Status400BadRequest, "Regra de negocio violada", exception.Message, ApiErrorCodes.BusinessRuleViolation),
            UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, "Nao autorizado", exception.Message, ApiErrorCodes.Unauthorized),
            InvalidOperationException => (StatusCodes.Status400BadRequest, "Operacao invalida", exception.Message, ApiErrorCodes.InvalidOperation),
            _ => (StatusCodes.Status500InternalServerError, "Erro interno", "Ocorreu um erro inesperado ao processar a requisicao.", ApiErrorCodes.InternalError)
        };

        if (status == StatusCodes.Status500InternalServerError)
        {
            _logger.LogError(exception, "Erro nao tratado em {Method} {Path}. TraceId: {TraceId}", context.Request.Method, context.Request.Path, context.TraceIdentifier);
        }
        else
        {
            _logger.LogWarning(
                exception,
                "Falha tratada em {Method} {Path}. Status: {StatusCode}. ErrorCode: {ErrorCode}. TraceId: {TraceId}",
                context.Request.Method,
                context.Request.Path,
                status,
                errorCode,
                context.TraceIdentifier);
        }

        var problem = ApiProblemDetails.Create(context, status, title, detail, errorCode);
        await ApiProblemDetails.WriteAsync(context, problem);
    }
}
