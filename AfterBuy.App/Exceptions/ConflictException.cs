using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AfterBuy.App.Exceptions
{
    public class ConflictException : ApiException
    {
        public ConflictException(string message) : base(409, message)
        {
        }
    }
}
