using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AfterBuy.App.Exceptions
{
    public class UnauthorizedException : ApiException
    {
        public UnauthorizedException(string message): base(401, message)
        {
            
        }
    }
}
