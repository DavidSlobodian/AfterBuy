using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AfterBuy.App.Services.AuthService.TokenGenerator
{
    public class AuthOptions
    {
        public string Issuer {  get; set; }
        public string Audience {  get; set; }
        public string Key {  get; set; }
        public double LifeTimeInMinutes {  get; set; }
    }
}
