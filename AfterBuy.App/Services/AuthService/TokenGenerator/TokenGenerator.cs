using AfterBuy.App.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace AfterBuy.App.Services.AuthService.TokenGenerator
{
    public class TokenGenerator : ITokenGenerator
    {
        private readonly AuthOptions _options;
        public TokenGenerator(IOptions<AuthOptions> options)
        {
            _options = options.Value;
        }
        public string GenerateToken(Guid id, string email, IList<string> roles)
        {
            var identity = GetIdentity(id, email, roles);

            var jwt = new JwtSecurityToken(
                issuer: _options.Issuer,
                audience: _options.Audience,
                claims: identity.Claims,
                expires: DateTime.UtcNow.AddMinutes(_options.LifeTimeInMinutes),
                signingCredentials: new SigningCredentials( 
                    new SymmetricSecurityKey(
                        Encoding.ASCII.GetBytes(_options.Key)),
                    SecurityAlgorithms.HmacSha256));

            return new JwtSecurityTokenHandler().WriteToken(jwt);
        }
        private static ClaimsIdentity GetIdentity(Guid id, string email, IList<string> roles)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, id.ToString()),
                new Claim(ClaimTypes.Email, email)
            };
            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }
            ClaimsIdentity claimsIdentity =
                new ClaimsIdentity(claims, "Token", ClaimsIdentity.DefaultNameClaimType,
                ClaimsIdentity.DefaultRoleClaimType);

            return claimsIdentity;
        }

        public string GenerateRefreshToken()
        {
            var tokenBytes = RandomNumberGenerator.GetBytes(32);
            return Convert.ToHexString(tokenBytes);
        }

        public string HashRefreshToken(string token)
        {
            var bytes = Encoding.UTF8.GetBytes(token);
            var hash = SHA256.HashData(bytes);
            return Convert.ToHexString(hash);
        }
    }
}
