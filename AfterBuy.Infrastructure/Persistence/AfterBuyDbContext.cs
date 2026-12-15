using AfterBuy.Domain.Entities;
using AfterBuy.App.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AfterBuy.Infrastructure.Persistence
{
    public class AfterBuyDbContext : IdentityDbContext<User, UserRole, Guid>
    {
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<Receipt> Receipts { get; set; }
        public DbSet<ReceiptItem> ReceiptItems { get; set; }
        public DbSet<ReceiptFile> ReceiptFiles { get; set; }
        public AfterBuyDbContext(DbContextOptions<AfterBuyDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AfterBuyDbContext).Assembly);
        }
    }
}
