using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AfterBuy.Domain.Entities
{
    public class ReceiptItem : BaseEntity
    {
        public Receipt Receipt { get; set; }
        public Guid ReceiptId { get; set; }
        public required string Name {  get; set; }
        public required decimal Quantity {  get; set; }
        public decimal? UnitPrice { get; set; }
        public decimal? TotalPrice { get; set;}
    }
}
