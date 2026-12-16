using AfterBuy.App.DTOs.Parsing;
using AfterBuy.App.Interfaces;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace AfterBuy.Infrastructure.Parsing
{
    public class GenericReceiptParser : IGenericReceiptParser
    {

        public ParsedReceiptDTO Parse(string rawOcrText)
        {
            return new ParsedReceiptDTO
            {
                FiscalNumber = ParseFiscalNumber(rawOcrText),
                TotalAmount = ParseTotalAmount(rawOcrText),
                PurchasedAt = ParseDate(rawOcrText),
                Items = new List<ParsedItemDTO>(),
                ReceiptNumber = ParseReceiptNumber(rawOcrText),
            };
        }

        private DateTimeOffset? ParseDate(string rawOcrText)
        {
            List<(DateTime Date, TimeOnly? Time)> validDates = new();

            Regex dateRegex = new Regex(
                @"(?<!\d)(?:0?[1-9]|[12]\d|3[01])([.\-/])(?:0?[1-9]|1[0-2])\1(?:\d{4}|\d{2})(?!\d)");

            string[] dateFormats =
            {
                "d.M.yyyy", "dd.MM.yyyy", "d.MM.yyyy", "dd.M.yyyy",
                "d/M/yyyy", "dd/MM/yyyy", "d/MM/yyyy", "dd/M/yyyy",
                "d-M-yyyy", "dd-MM-yyyy", "d-MM-yyyy", "dd-M-yyyy",

                "d.M.yy", "dd.MM.yy", "d.MM.yy", "dd.M.yy",
                "d/M/yy", "dd/MM/yy", "d/MM/yy", "dd/M/yy",
                "d-M-yy", "dd-MM-yy", "d-MM-yy", "dd-M-yy"
            };

            var kyiv = TimeZoneInfo.FindSystemTimeZoneById("Europe/Kyiv");

            foreach (Match match in dateRegex.Matches(rawOcrText))
            {
                if (DateTime.TryParseExact(
                    match.Value,
                    dateFormats,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime parsedDate))
                {
                    // Отримуємо текст після знайденої дати
                    string afterDate = rawOcrText[(match.Index + match.Length)..];

                    // Беремо залишок поточного рядка
                    string currentLine = afterDate.Split('\r', '\n')[0];

                    // Шукаємо час через наш окремий метод
                    TimeOnly? parsedTime = ParseTime(currentLine);

                    // Об'єднуємо дату та час

                    // Отримуємо часовий зсув Києва для цієї дати

                    validDates.Add((parsedDate.Date, parsedTime));
                }
            }

            // Перевіряємо унікальні календарні дати
            var uniqueDates = validDates.Select(x => x.Date).Distinct().ToList();

            if (uniqueDates.Count != 1)
                return null;

            // Беремо лише явно знайдені значення часу
            var uniqueTimes = validDates.Where(x => x.Time.HasValue).Select(x => x.Time!.Value).Distinct().ToList();

            if (uniqueTimes.Count > 1)
                return null;

            // Вибираємо час, якщо він присутній
            TimeSpan time = uniqueTimes.Count == 1
                ? uniqueTimes[0].ToTimeSpan()
                : TimeSpan.Zero;

            DateTime dateTime = uniqueDates[0].Add(time);

            TimeSpan offset = kyiv.GetUtcOffset(dateTime);

            return new DateTimeOffset(dateTime, offset);
        }

        private TimeOnly? ParseTime(string rawOcrText)
        {
            List<TimeOnly> validTimes = new();

            Regex timeRegex = new Regex(
                @"(?<![\d:])(?:[01]\d|2[0-3]):[0-5]\d(?::[0-5]\d)?(?![\d:])");

            string[] timeFormats =
            {
                "HH:mm:ss",
                "HH:mm"
            };

            foreach (Match match in timeRegex.Matches(rawOcrText))
            {
                if (TimeOnly.TryParseExact(
                    match.Value,
                    timeFormats,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out TimeOnly parsedTime))
                {
                    if (!validTimes.Contains(parsedTime))
                    {
                        validTimes.Add(parsedTime);
                    }
                }
            }

            return validTimes.Count == 1
                ? validTimes[0]
                : null;
        }
        private string? ParseReceiptNumber(string rawOcrText)
        {
            if (string.IsNullOrWhiteSpace(rawOcrText))
                return null;

            string pattern = @"^[ \t]*Документ[ \t]+(?:№|N|Ж)[ \t]*(?<number>[\p{L}\d]+(?:[-–][\p{L}\d]+)*)";

            Match match = Regex.Match(
                rawOcrText,
                pattern,
                RegexOptions.IgnoreCase | RegexOptions.Multiline);

            if (!match.Success)
                return null;

            return match.Groups["number"].Value;
        }
        private string? ParseFiscalNumber(string rawOcrText)
        {
            string pattern = @"(?:ЧЕК|YEK)\s*(?:№|N[eе]?)\s*(?<number>\d{5,})";

            Match match = Regex.Match(rawOcrText, pattern, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
            return match.Success ? match.Groups["number"].Value : null;
        }
        private decimal? ParseTotalAmount(string rawOcrText)
        {
            if (string.IsNullOrWhiteSpace(rawOcrText))
                return null;

            string[] priorities =
            {
                @"ДО[ \t]+(?:СПЛАТИ|ОПЛАТИ)", 
                @"(?:ВСЬОГО|РАЗОМ)", 
                @"СУМА"
            };

            foreach (string priority in priorities)
            {
                string pattern =
                    $@"^[ \t]*(?:{priority})[ \t]*:?[ \t]*(?<amount>\d+(?:[ \t\u00A0\u202F]\d+)*(?:[.,]\d{{1,2}})?)(?![\d.,])";

                MatchCollection matches = Regex.Matches(
                    rawOcrText,
                    pattern,
                    RegexOptions.IgnoreCase | RegexOptions.Multiline);

                HashSet<decimal> amounts = new();

                foreach (Match match in matches)
                {
                    string normalized = Regex.Replace(
                        match.Groups["amount"].Value,
                        @"\s+",
                        ""
                    ).Replace(',', '.');

                    if (decimal.TryParse(
                        normalized,
                        NumberStyles.AllowDecimalPoint,
                        CultureInfo.InvariantCulture,
                        out decimal amount))
                    {
                        amounts.Add(amount);
                    }
                }

                if (amounts.Count == 1)
                    return amounts.First();

                if (amounts.Count > 1)
                    return null;
            }

            return null;
        }
    }
}
