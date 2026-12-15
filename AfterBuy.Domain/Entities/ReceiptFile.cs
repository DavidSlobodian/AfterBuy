using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AfterBuy.Domain.Entities
{
    public class ReceiptFile : BaseEntity
    {
        public Receipt Receipt { get; set; }
        public Guid ReceiptId {  get; set; }
        public required string StorageKey {  get; set; }
        public required string FileName {  get; set; }
        public required string ContentType { get; set; }
        public long SizeBytes { get; set; }
        public string? RawOcrText {  get; set; }
    }
}
