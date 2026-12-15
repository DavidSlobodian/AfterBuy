using AfterBuy.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AfterBuy.App.DTOs.Output
{
    public class LoginOutputDTO
    {
        public Guid Id { get; set; }
        public string JWTToken {  get; set; }
        public string RefreshToken {  get; set; }
        public string Email {  get; set; }
    }
}
