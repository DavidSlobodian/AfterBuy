using AfterBuy.App.DTOs.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AfterBuy.App.DTOs.Output
{
    public class RegisterOutputDTO
    {
        public Guid Id { get; set; }
        public string Email {  get; set; }
        public string DisplayName {  get; set; }
        public DateTimeOffset CreatedAt { get; set; }
    }
}
