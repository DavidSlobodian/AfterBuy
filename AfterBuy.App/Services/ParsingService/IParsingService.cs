using AfterBuy.App.DTOs.Parsing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AfterBuy.App.Services.ParsingService
{
    public interface IParsingService
    {
        Task<ParsedReceiptDTO> ParseReceiptAsync(Guid receiptId, Guid userId);
    }
}
