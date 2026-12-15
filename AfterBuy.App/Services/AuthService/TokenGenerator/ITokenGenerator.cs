using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AfterBuy.App.Services.AuthService.TokenGenerator
{
    public interface ITokenGenerator
    {
        string GenerateToken(Guid id, string email, IList<string> roles);
        string GenerateRefreshToken();
        string HashRefreshToken(string token);
    }
}
