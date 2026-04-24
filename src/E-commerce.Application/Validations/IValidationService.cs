using E_commerce.Application.DTOs;
using FluentValidation;

namespace E_commerce.Application.Validations;

public interface IValidationService
{
    public Task<ServiceResponse> ValidateAsync<T>(T user, IValidator<T> validator); 
}
