using AfterBuy.App.DTOs.Input.Auth;
using AfterBuy.App.DTOs.Output;
using AfterBuy.App.Exceptions;
using AfterBuy.App.Identity;
using AfterBuy.App.Interfaces;
using AfterBuy.App.Services.AuthService.TokenGenerator;
using AfterBuy.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AfterBuy.App.Services.AuthService
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly ITokenGenerator _tokenGenerator;
        private readonly IRefreshTokenRepos _refreshTokenRepos;
        public AuthService(UserManager<User> userMng, SignInManager<User> signInManager, ITokenGenerator tknGen, IRefreshTokenRepos refrToken)
        {
            _userManager = userMng;
            _signInManager = signInManager;
            _tokenGenerator = tknGen;
            _refreshTokenRepos = refrToken;
        }
        public async Task<RegisterOutputDTO> Register(RegisterDTO registrationDTO)
        {
            registrationDTO.Email = registrationDTO.Email.Trim().ToLowerInvariant();
            if (await _userManager.FindByEmailAsync(registrationDTO.Email) != null)
            {
                throw new ConflictException("User with this email is already registered");
            }

            User user = new()
            {
                Email = registrationDTO.Email,
                UserName = registrationDTO.Email,
                DisplayName = registrationDTO.DisplayName,
                CreatedAt = DateTimeOffset.UtcNow
            };
            var result = await _userManager.CreateAsync(user, registrationDTO.Password);
            if (!result.Succeeded)
            {
                throw new BadRequestException(result.Errors.ToString());
            }
            return new()
            {
                Id = user.Id,
                DisplayName = registrationDTO.DisplayName,
                Email = registrationDTO.Email,
                CreatedAt = user.CreatedAt,
            };
        }
        public async Task<LoginOutputDTO> Login(LoginDTO loginDTO)
        {
            loginDTO.Email = loginDTO.Email.Trim().ToLowerInvariant();
            var user = await _userManager.FindByEmailAsync(loginDTO.Email);
            if (user == null)
            {
                throw new UnauthorizedException("The account wasn't found");
            }

            if (await _userManager.IsLockedOutAsync(user))
            {
                throw new ForbiddenException("Account locked due to multiple failed attempts. Please try again later");
            }

            var check = await _signInManager.CheckPasswordSignInAsync(user, loginDTO.Password, true);
            if(check.IsLockedOut)
            {
                throw new ForbiddenException("Account is blocked for 15 minutes for 5 wrong attempts");
            }
            if(!check.Succeeded)
            {
                throw new UnauthorizedException("Wrong login or password");
            }

            var refrToken = _tokenGenerator.GenerateRefreshToken();
            string hashed = _tokenGenerator.HashRefreshToken(refrToken);

            DateTimeOffset now = DateTimeOffset.UtcNow;
            RefreshToken refreshToken = new()
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                TokenHash = hashed,
                CreatedAt = now,
                ExpiresAt = now.AddDays(30),
                RevokedAt = null
            };

            await _refreshTokenRepos.AddAsync(refreshToken);

            var token = _tokenGenerator.GenerateToken(user.Id, user.Email, await _userManager.GetRolesAsync(user));
            return new()
            {
                Id = user.Id,
                Email = user.Email,
                JWTToken = token,
                RefreshToken = refrToken
            };
        }
        public async Task<LoginOutputDTO> Refresh(string token)
        {
            DateTimeOffset now = DateTimeOffset.UtcNow;
            var hashed = _tokenGenerator.HashRefreshToken(token);
            var oldToken = await _refreshTokenRepos.FindByHashAsync(hashed);
            if (oldToken == null || oldToken.RevokedAt != null || oldToken.ExpiresAt <= now)
            {
                throw new UnauthorizedException("Invalid refresh token");
            }

            var user = await _userManager.FindByIdAsync(oldToken.UserId.ToString());

            if (user == null)
            {
                throw new UnauthorizedException("Invalid refresh token");
            }
            if (await _userManager.IsLockedOutAsync(user))
            {
                throw new ForbiddenException("The account is blocked");
            }

            var newRefresh = _tokenGenerator.GenerateRefreshToken();
            var newHashed = _tokenGenerator.HashRefreshToken(newRefresh);
            RefreshToken newToken = new()
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                CreatedAt = now,
                TokenHash = newHashed,
                ExpiresAt = oldToken.ExpiresAt,
                RevokedAt = null
            };
            if (await _refreshTokenRepos.TryRotateAsync(oldToken.TokenHash, newToken, now))
            {
                return new()
                {
                    Id = user.Id,
                    Email = user.Email,
                    RefreshToken = newRefresh,
                    JWTToken = _tokenGenerator.GenerateToken(user.Id, user.Email, await _userManager.GetRolesAsync(user))
                };
            }
            throw new UnauthorizedException("Error token rotation");
        }
        public async Task<bool> Logout(string token)
        {
            DateTimeOffset now = DateTimeOffset.UtcNow;
            var hashed = _tokenGenerator.HashRefreshToken(token);
            return await _refreshTokenRepos.TryRevokeAsync(hashed, now);
        }
    }
}
