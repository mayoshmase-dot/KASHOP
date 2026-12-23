using KASHOP.BLL.Common;
using KASHOP.DAL.DTO.Request;
using KASHOP.DAL.DTO.Responses;
using KASHOP.DAL.Models;
using KASHOP.DAL.Repositories;
using Mapster;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace KASHOP.BLL.Settings
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplictionUser> _userManager;
        private readonly IConfiguration _configuration;
        private readonly ITokenService _tokenService;
        private readonly IEmailService _emailService;
        private readonly SignInManager<ApplictionUser> _signInManager;
        private readonly ILogger<AuthService> _logger;
        private readonly IUnitOfWork _unitOfWork;

        public AuthService(UserManager<ApplictionUser> userManager, IConfiguration configuration , ITokenService tokenService,
           SignInManager<ApplictionUser> signInManager, IEmailService emailService , ILogger<AuthService> logger ,IUnitOfWork unitOfWork
            )
        {
            _userManager = userManager;
            _configuration = configuration;
            _tokenService = tokenService;
            _emailService = emailService;
            _signInManager = signInManager;
            _logger = logger;
            _unitOfWork = unitOfWork;
        }
        public async Task<Result< bool >> RegisterAsync(RegisterRequest request)
        {
            var user = request.Adapt<ApplictionUser>();
            var result = await _userManager.CreateAsync(user, request.Password);
            if (!result.Succeeded)
                return Result<bool>.Validation(result.Errors.Select(e => e.Description).ToList());
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var anCodedToken = Uri.EscapeDataString(token);
            var link = $"https://localhost:7213/api/auth/confirm-email?userId={user.Id}&token={anCodedToken}";
            await _emailService.SendEmailAsync(user.Email, "Confirm Your Email" , " " + $"<div><h2>Welcome {user.UserName}</h2>" +
            "<p>Please confirm your email by clicking the link below</p>" +
            $"<a href={link}>Confirm Email</a></div>");
            await _userManager.AddToRoleAsync(user, "User");
            _logger.LogInformation("User {userId} registerd", user.Id);
            return Result<bool>.Success(true);
        }

        public async Task<Result<AuthTokens>> LoginAsync(LoginRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user is null)
            {
                _logger.LogWarning("login dfailed email not found {Email}", request.Email);
                return Result<AuthTokens>.UnAuthorized(["invaid email or password"]);
            }
            var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password, true);
            if (result.IsNotAllowed)
            {
                return Result<AuthTokens>.Forbidden(["confirm your email"]);
            }

            if (result.IsLockedOut)
                {
                return Result<AuthTokens>.Forbidden(["Account is locked , try again alter"]);
                }
            if (!result.Succeeded)
            {
                return Result<AuthTokens>.UnAuthorized(["invaid email or password"]);
            }

            var token = await _tokenService.GenerateJwt(user);
            var refreshToken = _tokenService.GenerateRefreshToken();
            var expiresAt = DateTime.UtcNow.AddDays(int.Parse(_configuration["Jwt:RefreshTokenDays"]));
            await _unitOfWork.refreshToken.CreateAsync(new RefreshToken
            {
             TokenHash = _tokenService.HashToken(refreshToken),
             ExpiresAt = expiresAt,
             UserId = user.Id
            });
            await _unitOfWork.SaveChangeAsync();
            return Result<AuthTokens>.Success(new AuthTokens { AccessToken = token, RefreshToken = refreshToken , RefreshTokenExpiresAt = expiresAt});
        }

        public async Task<Result<bool>> ConfirmEmailAsync(string userId, string token)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
                return Result<bool>.Validation(["invaid confirmation link"]);

            if (user.EmailConfirmed)
                return Result<bool>.Success(true);

            var result = await _userManager.ConfirmEmailAsync(user , token);
            return result.Succeeded ? Result<bool>.Success(true) : Result<bool>.Validation([""]) ; 
        }
        public async Task<Result<string>> RefreshAsync(string refreshToken)
        {
            var tokenHash = _tokenService.HashToken(refreshToken);
            var storedToken = await _unitOfWork.refreshToken.GetOneAsync(
                filter: t => t.TokenHash == tokenHash,
                includes: [t => t.User]
                );
            if(storedToken is null || !storedToken.IsActive)
            {
                _logger.LogWarning("refresh faild : invalid or expired refresh token");
                return Result<string>.UnAuthorized(["invalid or expired refresh token"]);
            };
            var accessToken = await _tokenService.GenerateJwt(storedToken.User);
            return Result<string>.Success(accessToken);
                }
        public async Task<Result<bool>> LogoutAsync(string refreshToken)
        {
            var tokenHash = _tokenService.HashToken(refreshToken);
            var storedToken = await _unitOfWork.refreshToken.GetOneAsync(
                includes: [t => t.User]
                );
            if (storedToken is null || !storedToken.IsActive)
            {
                return Result<bool>.Success(true);
            }
            storedToken.RevokedAt = DateTime.UtcNow;
            await _unitOfWork.SaveChangeAsync();
            return Result<bool>.Success(true);
        }

    }
};