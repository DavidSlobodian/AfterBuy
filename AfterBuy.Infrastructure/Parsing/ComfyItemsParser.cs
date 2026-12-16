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
        private const string ItemArrowPattern = @"(?:->|→|->>|-->|-→→|-»)";
        public ComfyItemsParser(IGenericReceiptParser genrc)
        {
            _genericParser = genrc;
        }

        public ParsedReceiptDTO Parse(string rawOcrText)
        {
            ParsedReceiptDTO? receipt = _genericParser.Parse(rawOcrText);
            receipt.MerchantName = "Comfy";
            receipt.FiscalNumber ??= ParseFiscalNumberFallback(rawOcrText);
            receipt.TotalAmount ??= ParseTotalAmountFallback(rawOcrText);
            receipt.Items = ParseItems(rawOcrText);

            CorrectBonusOcrPrice(receipt);
            CalculateLeftSum(receipt);
            ValidateItemsPrice(receipt);

            return receipt;
        }
        //Items
        private List<string> ExtractItemBlocks(string rawOcrText)
        {
            List<string> blocks = new();

            if (string.IsNullOrWhiteSpace(rawOcrText))
                return blocks;

            string[] lines = rawOcrText.Split(
                new[] { "\r\n", "\n", "\r" },
                StringSplitOptions.None);

            StringBuilder? currentBlock = null;


            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();

                if (string.IsNullOrWhiteSpace(line))
                    continue;

                // 1. Перевіряємо, чи закінчився список товарів
                bool isEndOfItems = Regex.IsMatch(line, 
                    @"^(?:Сума|Всього|Разом|До сплати|До оплати|ПДВ|Готівка|Решта|Видача)\b", RegexOptions.IgnoreCase);

                if (isEndOfItems)
                    break;

                // 2. Шукаємо наступний непорожній рядок
                string? nextLine = null;

                for (int j = i + 1; j < lines.Length; j++)
                {
                    if (!string.IsNullOrWhiteSpace(lines[j]))
                    {
                        nextLine = lines[j].Trim();
                        break;
                    }
                }

                // 3. Перевіряємо, чи поточний рядок — окрема сума
                bool isStandaloneAmount = Regex.IsMatch(
                    line, @"^\d[\d \t\u00A0\u202F]*[.,]\d{2}$");

                // 4. Перевіряємо, чи після суми йде ПДВ
                bool followedByVat = nextLine != null &&
                    Regex.IsMatch(
                        nextLine, @"^ПДВ\b", RegexOptions.IgnoreCase);

                if (isStandaloneAmount && followedByVat)
                    break;

                bool isNewItem = Regex.IsMatch(
                    line, @"^\d+\s*(?:->>|-->|-→→|->|-»|→)");

                if (isNewItem)
                {
                    //Зберігаємо новий товар
                    if (currentBlock != null)
                        blocks.Add(currentBlock.ToString());

                    //Починаємо наступний
                    currentBlock = new StringBuilder();
                    currentBlock.AppendLine(line);
                }
                else if (currentBlock != null)
                {
                    currentBlock.AppendLine(line);
                }
            }
            if (currentBlock != null)
            {
                blocks.Add(currentBlock.ToString());
            }
            return blocks;
        }

        private ParsedItemDTO? ParseItemBlock(string block)
        {
            if (string.IsNullOrWhiteSpace(block))
                return null;

            string normalizedBlock = Regex.Replace(
                block.Trim(), @"\s+", " ");

            // 1. Знаходимо код, стрілку та решту блока
            string pattern =
                @"^\d+\s*(?:->>|-->|-→→|->|-»|→)\s*(?<body>.+)$";

            Match match = Regex.Match(normalizedBlock, pattern);

            if (!match.Success)
                return null;

            string body = match.Groups["body"].Value.Trim();

            // 2. Шукаємо ціну наприкінці блока
            string pricePattern =
                @"\s+(?<price>\d+(?:[.,]\d{2})?)(?:\s+[AА])?\s*$";

            Match priceMatch = Regex.Match(body, pricePattern);

            string name = body;
            decimal? totalPrice = null;

            if (priceMatch.Success)
            {
                // Прибираємо ціну з назви
                name = body[..priceMatch.Index].Trim();

                string priceText = priceMatch.Groups["price"].Value
                    .Replace(',', '.');

                if (decimal.TryParse(
                    priceText,
                    NumberStyles.AllowDecimalPoint,
                    CultureInfo.InvariantCulture,
                    out decimal price))
                {
                    totalPrice = price;
                }
            }

            if (string.IsNullOrWhiteSpace(name))
                return null;

            return new ParsedItemDTO
            {
                Name = NormalizeItemName(name),
                TotalPrice = totalPrice
            };
        }
        private List<ParsedItemDTO> ParseItems(string rawOcrText)
        {
            List<ParsedItemDTO> items = new();
            List<string> extractedBocks = ExtractItemBlocks(rawOcrText);
            foreach (var block in extractedBocks)
            {
                ParsedItemDTO? item = ParseItemBlock(block);
                if (item != null)
                {
                    items.Add(item);
                }
            }
            return items;
        }

        //Price
        private void ValidateItemsPrice(ParsedReceiptDTO receipt)
        {
            if (receipt.TotalAmount == null)
            {
                if(receipt.Items.Count > 0 || receipt.Items.Any(x => x.TotalPrice == null))
                {
                    return;
                }

                receipt.TotalAmount = receipt.Items.Sum(x => x.TotalPrice!.Value);
                return;
            }
            foreach(var item in receipt.Items)
            {
                if(item.TotalPrice > receipt.TotalAmount)
                {
                    item.TotalPrice = null;
                }
            }
        }
        private void CalculateLeftSum(ParsedReceiptDTO receipt)
        {
            int count = receipt.Items.Count;
            decimal? sum = 0m;
            foreach(var item in receipt.Items)
            {
                Console.WriteLine(item.TotalPrice);
            }
            if(receipt.Items.Count(x => x.TotalPrice == null) == 1 && receipt.TotalAmount != null)
            {
                sum = receipt.TotalAmount - CalculateItemsTotal(receipt);
                receipt.Items.First(x => x.TotalPrice == null).TotalPrice = sum ;
            }
        }

        private decimal CalculateItemsTotal(ParsedReceiptDTO receipt)
        {
            return receipt.Items.Sum(x => x.TotalPrice ?? 0m);
        }
        private void CorrectBonusOcrPrice(ParsedReceiptDTO receipt)
        {
            if (receipt.TotalAmount is not decimal total || total <= 0)
                return;

            foreach (var item in receipt.Items)
            {
                // Виправляємо лише бонусні позиції
                if (item.Name?.Contains("Бонус", StringComparison.OrdinalIgnoreCase) != true)
                    continue;

                if (item.TotalPrice is not decimal price)
                    continue;

                // Ціна не повинна перевищувати весь чек
                if (price <= total)
                    continue;

                // Поки обробляємо лише цілі числа,
                // у яких OCR міг загубити крапку
                if (price != decimal.Truncate(price))
                    continue;

                string digits = price.ToString(
                    "0", CultureInfo.InvariantCulture);

                if (digits.Length < 4 || digits.Length > 8)
                    continue;

                // Сума інших уже розпізнаних товарів
                decimal otherItemsTotal = receipt.Items
                    .Where(x => !ReferenceEquals(x, item))
                    .Sum(x => x.TotalPrice ?? 0m);

                decimal availableAmount = total - otherItemsTotal;

                if (availableAmount <= 0)
                    continue;

                HashSet<decimal> candidates = new();

                candidates.Add(price / 100m);

                for (int i = 0; i < digits.Length; i++)
                {
                    string correctedDigits = digits.Remove(i, 1);

                    if (decimal.TryParse(
                        correctedDigits,
                        NumberStyles.None,
                        CultureInfo.InvariantCulture,
                        out decimal number))
                    {
                        candidates.Add(number / 100m);
                    }
                }

                // Залишаємо лише суми, які можуть поміститись в заг суму чеку
                decimal[] validCandidates = candidates
                    .Where(x => x > 0 && x <= availableAmount).ToArray();

                // Виправляємо тільки якщо варіант один
                if (validCandidates.Length == 1)
                {
                    item.TotalPrice = validCandidates[0];
                }
            }
        }

        private decimal? ParseTotalAmountFallback(string rawOcrText)
        {
            if (string.IsNullOrWhiteSpace(rawOcrText))
                return null;

            string[] lines = Regex.Split(rawOcrText, @"\r\n|\n|\r")
                .Select(line => line.Trim())
                .Where(line => !string.IsNullOrWhiteSpace(line))
                .ToArray();

            decimal? totalAmount = null;

            for (int i = 0; i < lines.Length - 1; i++)
            {
                string currentLine = lines[i];
                string nextLine = lines[i + 1];

                // цкей рядок має містити лише суму
                Match amountMatch = Regex.Match(
                    currentLine,
                    @"^(?<amount>\d[\d \s\u00A0\u202F]*[.,]\d{2})$");

                if (!amountMatch.Success)
                    continue;

                // Наступний рядок повинен починатися з ПДВ
                bool isVatLine = Regex.IsMatch(
                    nextLine,
                    @"^ПДВ\b",
                    RegexOptions.IgnoreCase);

                if (!isVatLine)
                    continue;

                string amountText = amountMatch.Groups["amount"].Value;

                amountText = Regex.Replace(
                    amountText,
                    @"[\s\u00A0\u202F]",
                    "");

                amountText = amountText.Replace(',', '.');

                if (!decimal.TryParse(
                    amountText,
                    NumberStyles.AllowDecimalPoint,
                    CultureInfo.InvariantCulture,
                    out decimal amount))
                {
                    continue;
                }

                if (amount < 0)
                    continue;

                if (totalAmount.HasValue && totalAmount.Value != amount)
                    return null;

                totalAmount = amount;
            }

            return totalAmount;
        }


        public string NormalizeItemName(string name)
        {
            string normalized = Regex.Replace(
                name,
                @"\b[CС][oо]\s*nfy\b",
                "Comfy",
                RegexOptions.IgnoreCase);

            normalized = Regex.Replace(
                normalized,
                @"\b[CС][oо]\s*[nm]fy\b",
                "Comfy",
                RegexOptions.IgnoreCase);


            normalized = Regex.Replace(
                normalized,
                @"\b[KК][aа][pр][tт][aа]\b",
                "Карта",
                RegexOptions.IgnoreCase);

            normalized = Regex.Replace(
                normalized,
                @"\b[bб][oо][hн][yу][cс][hн][eе]\b",
                "Бонусне",
                RegexOptions.IgnoreCase);

            normalized = Regex.Replace(
                normalized,
                @"\bБон\s+ус\b",
                "Бонус",
                RegexOptions.IgnoreCase);

            normalized = Regex.Replace(
                normalized,
                @"\b(?:[СC][мm][аa][рp][тt]\s*[фfдdеeвv][оo][нh]|Сивртеон)\b",
                "Смартфон",
                RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

            return normalized;
        }
        private string? ParseFiscalNumberFallback(string rawOcrText)
        {
            string pattern =
                @"^[ \t]*Y[EЕ][KК][ \t]*(?:N|№)[ \t]*(?<number>\d+)";

            Match match = Regex.Match(
                rawOcrText,
                pattern,
                RegexOptions.IgnoreCase | RegexOptions.Multiline);

            return match.Success
                ? match.Groups["number"].Value
                : null;
        }
    }
}
