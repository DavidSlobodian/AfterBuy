using AfterBuy.App.DTOs.Output;
using AfterBuy.App.DTOs.Parsing;
using AfterBuy.App.Exceptions;
using AfterBuy.App.Interfaces;
using AfterBuy.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AfterBuy.App.Services.ParsingService
{
    public class ParsingService : IParsingService
    {
        private readonly IReceiptRepos _receiptRepos;
        private readonly IComfyItemsParser _comfyItemsParser;
        private readonly IGenericReceiptParser _genericParser;
        public ParsingService(IReceiptRepos receiptRepos, IComfyItemsParser comfyItemsParser, IGenericReceiptParser genericParser)
        {
            _receiptRepos = receiptRepos;
            _comfyItemsParser = comfyItemsParser;
            _genericParser = genericParser;
        }

        public async Task<ParsedReceiptDTO> ParseReceiptAsync(Guid receiptId, Guid userId)
        {
            ReceiptOutputDTO? receipt =
                await _receiptRepos.GetReceipt(receiptId, userId);

            if (receipt == null)
                throw new NotFoundException("The receipt wasn't found");

            string? rawOcr =
                await _receiptRepos.GetRawOcrTextAsync(receiptId, userId);

            if (string.IsNullOrWhiteSpace(rawOcr))
                throw new BadRequestException("OCR hasn't been processed");

            string header = string.Join(
                "\n",
                rawOcr.Split('\n', StringSplitOptions.RemoveEmptyEntries)
                      .Take(12));

            if (IsComfyReceipt(header))
                return _comfyItemsParser.Parse(rawOcr);

            return _genericParser.Parse(rawOcr);
        }

        private bool IsComfyReceipt(string header)
        {
            string pattern =
                @"(?<![\p{L}\p{N}])[CСKК][OО0][MМNН][FФ][YУIІ](?![\p{L}\p{N}])";

            return Regex.IsMatch(
                header,
                pattern,
                RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        }


    }
}
