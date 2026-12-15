using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AfterBuy.App.DTOs.Input.Auth
{
    public class RegisterDTO
    {
        [Required]
        [EmailAddress]
        public string Email {  get; set; }

        [Required]
        [StringLength(50, MinimumLength = 6, ErrorMessage = "The password must be between 6 and 50 symbols")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [Required]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "The login must be between 3 and 50 symbols")]
        public string DisplayName {  get; set; }
    }
}
