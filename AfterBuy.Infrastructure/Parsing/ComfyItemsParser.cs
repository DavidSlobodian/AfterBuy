using AfterBuy.App.DTOs.Parsing;
using AfterBuy.App.Interfaces;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AfterBuy.Infrastructure.Parsing
{
    public class ComfyItemsParser : IComfyItemsParser
    {
        private readonly IGenericReceiptParser _genericParser;
        public ComfyItemsParser(IGenericReceiptParser genrc)
        {
            _genericParser = genrc;
        }
        public List<string> ExtractItemBlocks(string rawOcrText)
        {
            List<string> blocks = new();

            if (string.IsNullOrWhiteSpace(rawOcrText))
                return blocks;

            string[] lines = rawOcrText.Split(
                new[] { "\r\n", "\n", "\r" },
                StringSplitOptions.None);

            StringBuilder? currentBlock = null;

            foreach (string rawLine in lines)
            {
                string line = rawLine.Trim();

                if (string.IsNullOrWhiteSpace(line))
                    continue;

                // Кінець списку товарів
                if (Regex.IsMatch(
                    line,
                    @"^(?:Сума|Всього|Разом|До сплати|До оплати)\b",
                    RegexOptions.IgnoreCase))
                {
                    break;
                }

                // Початок нової позиції: 1209585 -> ...
                bool isNewItem = Regex.IsMatch(
                    line,
                    @"^\d+\s*(?:->|→)");

                if (isNewItem)
                {
                    // Зберігаємо попередню позицію
                    if (currentBlock != null)
                        blocks.Add(currentBlock.ToString());

                    // Починаємо нову позицію
                    currentBlock = new StringBuilder();
                    currentBlock.AppendLine(line);
                }
                else if (currentBlock != null)
                {
                    // Продовження назви або інформації про товар
                    currentBlock.AppendLine(line);
                }
            }

            // Зберігаємо останню позицію
            if (currentBlock != null)
                blocks.Add(currentBlock.ToString());

            return blocks;
        }
        public ParsedItemDTO? ParseItemBlock(string block)
        {
            ParsedItemDTO parsedItem = new();
            string normalizedBlock = Regex.Replace(block.Trim(), @"\s+", " ");
            string pattern = @"^\d+\s*(?:->|→)\s*(?<item>.+?)\s+(?<price>\d+(?:[.,]\d{2})?)(?:\s+[AА])?\s*$";

            Match match = Regex.Match(normalizedBlock, pattern, RegexOptions.Multiline);
            string item = match.Groups["item"].Value;

            string priceText = match.Groups["price"].Value.Replace(',', '.');

            bool parsed = decimal.TryParse(
                priceText,
                NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture,
                out decimal price);

            parsedItem.Name = item;
            parsedItem.TotalPrice = price;

            return parsedItem;
        }

        public List<ParsedItemDTO> ParseItems(string rawOcrText)
        {
            List<ParsedItemDTO> items = new();
            List<string> extractedBocks = ExtractItemBlocks(rawOcrText);
            foreach(var block in extractedBocks)
            {
                ParsedItemDTO? item = ParseItemBlock(block);
                if(item != null)
                {
                    items.Add(item);
                }
            }
            return items;
        }
        public ParsedReceiptDTO Parse(string rawOcrText)
        {
            ParsedReceiptDTO? receipt = _genericParser.Parse(rawOcrText);
            if(receipt == null)
            {
                receipt = new ParsedReceiptDTO();
            }
            receipt.Items = ParseItems(rawOcrText);
            return receipt;
        }

    }
}
