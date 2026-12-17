using AfterBuy.App.DTOs.Output;
using AfterBuy.Domain.Entities;
using AfterBuy.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AfterBuy.App.Interfaces
{
    public interface IReceiptRepos
    {
        Task<string?> GetReceiptStorageKeyAsync(Guid receiptId, Guid userId);
        Task<List<ReceiptOutputDTO>> GetReceipts(Guid userId);
        Task<ReceiptOutputDTO?> GetReceipt(Guid receiptId, Guid userId);
        Task<Guid> AddReceipt(Receipt receipt);
        Task SaveOcrTextAsync(Guid receiptId, Guid userId, string rawOcrText);
        Task<string?> GetRawOcrTextAsync(Guid receiptId, Guid userId);
        Task SetReceiptStatusAsync(Guid receiptId, Guid userId, ReceiptStatus status);
        Task SaveOcrResultAsync(Guid receiptId, Guid userId, Guid attemptId, string rawOcrText);
        Task<Guid?> TryStartReceiptProcessingAsync(Guid receiptId, Guid userId);
        Task<bool> TryFailReceiptProcessingAsync(Guid receiptId, Guid userId, Guid attemptId);
        Task<Receipt?> GetDBReceipt(Guid receiptId, Guid userId);
        void RemoveItems(IEnumerable<ReceiptItem> items);
        Task SaveChangesAsync(CancellationToken token = default);
    }
}
