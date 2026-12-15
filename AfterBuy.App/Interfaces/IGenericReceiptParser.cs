using AfterBuy.App.DTOs.Parsing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AfterBuy.App.Interfaces
{
    public interface IGenericReceiptParser
    {
        ParsedReceiptDTO Parse(string rawOcrText);

    }
}
