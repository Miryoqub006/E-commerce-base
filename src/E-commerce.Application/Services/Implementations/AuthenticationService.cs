using AutoMapper;
using E_commerce.Application.DTOs;
using E_commerce.Application.DTOs.Identity;
using E_commerce.Application.Services.Interfaces.Authentification;
using E_commerce.Application.Services.Interfaces.Logging;
using E_commerce.Application.Validations;
using E_commerce.Domain.Entities.Auth;
using E_commerce.Domain.Interfaces.Authentification;
using FluentValidation;
using System;

namespace E_commerce.Application.Services.Implementations;

public class AuthenticationService : IAuthentificationService
{
    private readonly IUserManagement _userManagement;
    private readonly IRoleManagement _roleManagement;
    private readonly ITokenManagement _tokenManagement;
    private readonly IAppLogger<AuthenticationService> _logger;
    private readonly IMapper _mapper;
    private readonly IValidator<CreateUser> _createUserValidator;
    private readonly IValidator<LoginUser> _loginUserValidator;
    private readonly IValidationService _validationService;
    public AuthenticationService(IUserManagement userManagement,
                                 IRoleManagement roleManagement,
                                 ITokenManagement tokenManagement,
                                 IAppLogger<AuthenticationService> logger,
                                 IMapper mapper,
                                 IValidator<CreateUser> createUserValidator,
                                 IValidator<LoginUser> loginUserValidator,
                                 IValidationService validationService)
    {
        _userManagement = userManagement;
        _roleManagement = roleManagement;
        _tokenManagement = tokenManagement;
        _logger = logger;
        _validationService = validationService;
        _mapper = mapper;
        _createUserValidator = createUserValidator;
        _loginUserValidator = loginUserValidator;
    }
    public async Task<ServiceResponse> RegisterAsync(CreateUser createUser)
    {
       var validationResult = await _validationService.ValidateAsync(createUser, _createUserValidator);
        if(!validationResult.Success)
        {
            return new ServiceResponse
            {
                Success = false,
                Message = validationResult.Message
            };
        }

        var mappedUser = _mapper.Map<AppUser>(createUser);
        mappedUser.UserName = createUser.Email;
        mappedUser.PasswordHash = createUser.Password; 

        var result = await _userManagement.CreateUserAsync(mappedUser);

        if (!result)
        {  
            return new ServiceResponse
            {
                Message = "User registration failed. Please try again."
            };
        }

        var _user = await _userManagement.GetUserByEmailAsync(createUser.Email);
        string roleName = "";
        var allUsers = await _userManagement.GetAllUsersAsync();

         if (allUsers.Count() != 1)
         {
            roleName = "User";
         }
        else
        {
            roleName = "Admin";
        }

        var assignRoleResult = await _roleManagement.SetUserToRoleAsync(_user!, roleName);

        if (!assignRoleResult)
        {
            int removeUserResult = await _userManagement.RemoveUserByEmailAsync(_user!.Email!);
            if(removeUserResult <= 0)
            {
                _logger.LogError(new Exception("User registration failed and rollback failed and with assignment role issue"),
                                              $"User registration failed for email: {createUser.Email} and rollback failed" );
                return new ServiceResponse
                {
                   Message = "User registration failed and rollback failed. Please contact support."
                };
            }
        }
        
        return new ServiceResponse
        {
            Success = true,
            Message = "Account created successfully."
        };
    }

    public async Task<LoginResponse> LoginAsync(LoginUser loginUser)
    {
       var validationResult = await _validationService.ValidateAsync(loginUser, _loginUserValidator);
        if(!validationResult.Success)
        {
            
            return new LoginResponse
            {
                message = validationResult.Message
            };
        }
        var mappedUser = _mapper.Map<AppUser>(loginUser);
        mappedUser.UserName = loginUser.Email;

        bool loginResult = await _userManagement.LoginUserAsync(loginUser.Email, loginUser.Password);

        if (!loginResult)
        {
            
            return new LoginResponse
            {
                message = "Invalid email or password."
            };
        }

        var user = await _userManagement.GetUserByEmailAsync(loginUser.Email);
        var claims = await _userManagement.GetUserClaimsAsync(user!.Email!);

        string jwtToken = _tokenManagement.GenerateToken(claims);
        string refreshToken = _tokenManagement.GetRefreshToken();

        int saveRefreshTokenResult = await _tokenManagement.AddRefreshTokenAsync(user.Id, refreshToken);

        if (saveRefreshTokenResult <= 0)
        {
            _logger.LogError(new Exception("Failed to save refresh token"),
                                              $"Failed to save refresh token for user with email: {loginUser.Email}" );
            return new LoginResponse
            {
                message = "Something went wrong. Please contact support."
            };
        }

        return new LoginResponse
        {
            success = true,
            message = "Login successful.",
            token = jwtToken,
            refreshToken = refreshToken
        };
    }

    public async Task<LoginResponse> ReviveTokenAsync(string refreshToken)
    {
        var validationResult = await  _tokenManagement.ValidateRefreshTokenAsync(refreshToken);
        if (!validationResult)
        {
            return new LoginResponse
            {
                message = "Invalid refresh token."
            };
        }
        var userId = await _tokenManagement.GetUserIdByRefreshTokenAsync(refreshToken);
        var user = await _userManagement.GetUserByIdAsync(userId);
        var claims = await _userManagement.GetUserClaimsAsync(user!.Email!);
        string newJwtToken = _tokenManagement.GenerateToken(claims);
        string newRefreshToken = _tokenManagement.GetRefreshToken();

        await _tokenManagement.UpdateRefreshTokenAsync(userId, newRefreshToken);

        return new LoginResponse
        {
            success = true,
            message = "Token revived successfully.",
            token = newJwtToken,
            refreshToken = newRefreshToken
        };  
    }

    
}
