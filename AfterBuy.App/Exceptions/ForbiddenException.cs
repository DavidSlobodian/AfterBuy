using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AfterBuy.App.Exceptions
{
    public class ForbiddenException : ApiException
    {
        public ForbiddenException(string message) :base(403, message)
        {
            
        }
    }
}
