using E_commerce.Application.DTOs;
using FluentValidation;

namespace E_commerce.Application.Validations;

public class ValidationService : IValidationService
{
    public async Task<ServiceResponse> ValidateAsync<T>(T user, IValidator<T> validator)
    {
        var validationResult = await validator.ValidateAsync(user);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            string errorMessage = string.Join("; ", errors);
            return new ServiceResponse
            {
                Message = errorMessage
            };
        }

        return new ServiceResponse { Success = true };
    }
}
