using AfterBuy.App.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AfterBuy.Domain.Entities;
using AfterBuy.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AfterBuy.Infrastructure.Repository
{
    public class RefreshTokenRepos : IRefreshTokenRepos
    {
        private readonly AfterBuyDbContext _dbContext;
        public RefreshTokenRepos(AfterBuyDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task AddAsync(RefreshToken token)
        {
            _dbContext.RefreshTokens.Add(token);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<RefreshToken?> FindByHashAsync(string hash)
        {
            var token = await _dbContext.RefreshTokens.AsNoTracking().FirstOrDefaultAsync(x => x.TokenHash == hash);
            return token;
        }

        public async Task<bool> TryRotateAsync(string oldTokenHash, RefreshToken newToken, DateTimeOffset now)
        {
            await using (var transaction = await _dbContext.Database.BeginTransactionAsync())
            {
                var affectedRows = await _dbContext.RefreshTokens
                .Where(x =>
                    x.TokenHash == oldTokenHash &&
                    x.RevokedAt == null &&
                    x.ExpiresAt > now)
                .ExecuteUpdateAsync(u => u.SetProperty(g => g.RevokedAt, now));

                if (affectedRows == 1)
                {
                    await AddAsync(newToken);
                    await transaction.CommitAsync();
                    return true;
                }
                else
                {
                    await transaction.RollbackAsync();
                }
            }
            return false;
        }
        public async Task<bool> TryRevokeAsync(string tokenHash, DateTimeOffset now)
        {
            var affectedRows = await _dbContext.RefreshTokens
                .Where(x => x.TokenHash == tokenHash &&
                    x.RevokedAt == null &&
                    x.ExpiresAt > now)
                .ExecuteUpdateAsync(u => u.SetProperty(g => g.RevokedAt, now));
            return affectedRows == 1;
        }
    }

}
