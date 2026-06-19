using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FoodFlow.Api.Common;

public static class ApiProblemDetails
{
    public static ProblemDetails Create(HttpContext context, int status, string title, string detail, string errorCode)
    {
        var problem = new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = detail,
            Instance = context.Request.Path
        };

        Enrich(problem, context, errorCode);
        return problem;
    }

    public static ValidationProblemDetails CreateValidation(HttpContext context, ModelStateDictionary modelState)
    {
        var problem = new ValidationProblemDetails(modelState)
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Requisicao invalida",
            Detail = "Corrija os campos informados e tente novamente.",
            Instance = context.Request.Path
        };

        Enrich(problem, context, ApiErrorCodes.ValidationError);
        return problem;
    }

    public static async Task WriteAsync(HttpContext context, ProblemDetails problem)
    {
        context.Response.StatusCode = problem.Status ?? StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/problem+json";
        await context.Response.WriteAsJsonAsync(problem);
    }

    private static void Enrich(ProblemDetails problem, HttpContext context, string errorCode)
    {
        problem.Extensions["traceId"] = Activity.Current?.Id ?? context.TraceIdentifier;
        problem.Extensions["errorCode"] = errorCode;
    }
}
