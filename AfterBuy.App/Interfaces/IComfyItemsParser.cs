using AfterBuy.App.DTOs.Parsing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AfterBuy.App.Interfaces
{
    public interface IComfyItemsParser
    {
        List<string> ExtractItemBlocks(string rawOcrText);
        ParsedItemDTO? ParseItemBlock(string block);
        List<ParsedItemDTO> ParseItems(string rawOcrText);
        ParsedReceiptDTO Parse(string rawOcrText);
    }
}
