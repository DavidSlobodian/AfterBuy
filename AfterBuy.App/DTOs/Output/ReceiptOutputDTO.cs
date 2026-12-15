using AfterBuy.Domain.Entities;
using AfterBuy.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AfterBuy.App.DTOs.Output
{
    public class ReceiptOutputDTO
    {
        public Guid Id { get; set; }
        public string? MerchantName { get; set; }
        public string? ReceiptNumber { get; set; }
        public string? FiscalNumber { get; set; }
        public DateTimeOffset? PurchasedAt { get; set; }
        public decimal? TotalAmount { get; set; }
        public string Currency { get; set; }
        public ReceiptStatus Status { get; set; }
        //public ICollection<ReceiptItem>? Items { get; set; } 
        //public ICollection<ReceiptFile>? Files { get; set; }

    }
}
