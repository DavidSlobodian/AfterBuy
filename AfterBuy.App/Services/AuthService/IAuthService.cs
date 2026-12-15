using AfterBuy.App.DTOs.Input.Auth;
using AfterBuy.App.DTOs.Output;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AfterBuy.App.Services.AuthService
{
    public interface IAuthService
    {
        Task<RegisterOutputDTO> Register(RegisterDTO registrationDTO);
        Task<LoginOutputDTO> Login(LoginDTO loginDTO);
        Task<LoginOutputDTO> Refresh(string refreshToken);
        Task<bool> Logout(string refreshToken);
    }
}
