using AfterBuy.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AfterBuy.App.Interfaces
{
    public interface IRefreshTokenRepos
    {
        Task AddAsync(RefreshToken token);
        Task<RefreshToken?> FindByHashAsync(string hash);
        Task<bool> TryRotateAsync(string oldTokenHash, RefreshToken newToken, DateTimeOffset now);
        Task<bool> TryRevokeAsync(string tokenHash, DateTimeOffset now);
    }
}
