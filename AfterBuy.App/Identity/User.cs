using AfterBuy.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AfterBuy.App.Identity
{
    public class User : IdentityUser<Guid>
    {
        public string? DisplayName {  get; set; }
        public DateTimeOffset CreatedAt { get; set; }
    }
}
