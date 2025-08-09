using FluentValidation.Results;

namespace Application.Services.Abstraction
{
    public interface IValidationService
    {
        Task<ValidationResult> ValidateAsync<T>(T model);
    }
}
