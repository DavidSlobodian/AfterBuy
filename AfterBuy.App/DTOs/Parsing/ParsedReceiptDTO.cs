using AfterBuy.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AfterBuy.App.DTOs.Parsing
{
    public class ParsedReceiptDTO
    {
        public string? MerchantName {  get; set; }
        public string? ReceiptNumber {  get; set; }
        public DateTimeOffset? PurchasedAt {  get; set; }
        public decimal? TotalAmount { get; set; }
        public string? FiscalNumber {  get; set; }
        public List<ParsedItemDTO> Items { get; set; } = new();
    }
}
