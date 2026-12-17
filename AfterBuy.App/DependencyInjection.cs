using AfterBuy.App.DTOs.Input;
using AfterBuy.App.Services.AuthService;
using AfterBuy.App.Services.AuthService.TokenGenerator;
using AfterBuy.App.Services.ParsingService;
using AfterBuy.App.Services.ReceiptService;
using AfterBuy.App.Validators;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AfterBuy.App
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<ITokenGenerator, TokenGenerator>();
            services.AddScoped<IReceiptService, ReceiptService>();
            services.AddScoped<IParsingService, ParsingService>();
            services.AddScoped<IValidator<ConfirmReceiptDTO>, ReceiptConfirmationValidator>();

            return services;
        }
    }
}
