using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AfterBuy.App.Identity;
using AfterBuy.Infrastructure.Persistence;
using AfterBuy.App.Services.AuthService;
using AfterBuy.App.Services.AuthService.TokenGenerator;
using AfterBuy.App.Interfaces;
using AfterBuy.Infrastructure.Repository;
using AfterBuy.App.Services.ReceiptService;
using AfterBuy.Infrastructure.Parsing;
using AfterBuy.App.Services.ParsingService;
using AfterBuy.App.DTOs.Input;
using AfterBuy.App.Validators;
using FluentValidation;

namespace AfterBuy.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var connectionString = configuration
                .GetConnectionString("devDb")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

            services.AddDbContext<AfterBuyDbContext>(options =>
                options.UseNpgsql(connectionString));

            services.AddIdentityCore<User>(options =>
            {
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.AllowedForNewUsers = true;

                options.User.RequireUniqueEmail = true;
            })
                 .AddRoles<UserRole>()
                 .AddEntityFrameworkStores<AfterBuyDbContext>()
                 .AddSignInManager()
                 .AddDefaultTokenProviders();

            services.AddScoped<IRefreshTokenRepos, RefreshTokenRepos>();
            services.AddScoped<IReceiptRepos, ReceiptRepos>();
            services.AddScoped<IFileStorageRepos, FileStorageRepos>();
            services.AddScoped<IOcrService, OcrService>();
            services.AddScoped<IGenericReceiptParser, GenericReceiptParser>();
            services.AddScoped<IComfyItemsParser, ComfyItemsParser>();

            return services;
        }
    }
}
