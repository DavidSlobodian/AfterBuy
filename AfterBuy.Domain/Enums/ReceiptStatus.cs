using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AfterBuy.Domain.Enums
{
    public enum ReceiptStatus
    {
        Pending,
        Processing,
        ReviewRequired,
        Confirmed,
        Failed
    }
}
