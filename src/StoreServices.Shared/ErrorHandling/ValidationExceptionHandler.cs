using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;

namespace StoreServices.Shared.ErrorHandling;

/// <summary>Convierte los errores de validación en una respuesta 400 con el detalle por campo.</summary>
public class ValidationExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is not ValidationException validationException) return false;

        await Results.ValidationProblem(GetErrors(validationException)).ExecuteAsync(httpContext);
        return true;
    }

    private static Dictionary<string, string[]> GetErrors(ValidationException exception)
    {
        return exception.Errors
            .GroupBy(error => error.PropertyName, error => error.ErrorMessage)
            .ToDictionary(group => group.Key, group => group.ToArray());
    }
}
