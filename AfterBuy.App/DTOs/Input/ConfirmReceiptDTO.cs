using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AfterBuy.App.DTOs.Input
{
    public class ConfirmReceiptDTO
    {
        public string? MerchantName { get; set; }
        public DateTimeOffset? PurchasedAt { get; set; }
        public decimal? TotalAmount { get; set; }
        public string? FiscalNumber { get; set; }
        public string? ReceiptNumber { get; set; }
        public List<ConfirmReceiptItemDTO> Items { get; set; } = new();
    }
}
