using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace EmployeeBackend.Utils;

public static class ValidationHelper
{
    public static IResult? Validate<T>(T model)
    {
        if (model is null)  return Results.BadRequest(new { message = "Model is null" });

        var validationResults = new List<ValidationResult>();
        var validationContext = new ValidationContext(model);


        if (!Validator.TryValidateObject(model, validationContext, validationResults, true))
        {
            var errors = validationResults.ToDictionary(
                vr => vr.MemberNames.FirstOrDefault() ?? string.Empty,
                vr => new string[] { vr.ErrorMessage ?? "Invalid" }
            );
            return Results.ValidationProblem(errors);
        }
        return null;
    }
}