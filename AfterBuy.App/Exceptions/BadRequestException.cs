using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AfterBuy.App.Exceptions
{
    public class BadRequestException : ApiException
    {
        public BadRequestException(string message) : base(400, message)
        {
            
        }
    }
}
