using AfterBuy.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AfterBuy.Domain.Entities
{
    public class Receipt : BaseEntity
    {
        public Guid UserId { get; set; }
        public string? MerchantName {  get; set; }
        public string? ReceiptNumber { get; set; }
        public string? FiscalNumber {  get; set; }
        public DateTimeOffset? PurchasedAt { get; set; }
        public decimal? TotalAmount { get; set; }
        public string Currency { get; set; } 
        public ReceiptStatus Status { get; set; }
        public ICollection<ReceiptItem> Items { get; set; } = new List<ReceiptItem>();
        public ICollection<ReceiptFile> Files { get; set; } = new List<ReceiptFile>();
        public DateTimeOffset? ProcessingStartedAt { get; set; }
        public Guid? ProcessingAttemptId { get; set; }
    }
}
