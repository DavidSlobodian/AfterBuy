using AfterBuy.App.DTOs.Output;
using AfterBuy.App.Exceptions;
using AfterBuy.App.Interfaces;
using AfterBuy.Domain.Entities;
using AfterBuy.Domain.Enums;
using AfterBuy.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AfterBuy.Infrastructure.Repository
{
    public class ReceiptRepos : IReceiptRepos
    {
        private readonly AfterBuyDbContext _dbContext;
        public ReceiptRepos(AfterBuyDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<string?> GetReceiptStorageKeyAsync(Guid receiptId, Guid userId)
        {
            Receipt? receipt = await _dbContext.Receipts.AsNoTracking().FirstOrDefaultAsync(x => x.Id == receiptId && x.UserId == userId);
            if (receipt == null)
            {
                return null;
            }
            return await _dbContext.ReceiptFiles.Where(x => x.ReceiptId == receipt.Id).Select(x => x.StorageKey).FirstOrDefaultAsync();
        }

        public async Task<ReceiptOutputDTO?> GetReceipt(Guid receiptId, Guid userId)
        {
            var receipt = await _dbContext.Receipts
                .AsNoTracking()
                .Where(x => x.Id == receiptId && x.UserId == userId)
                .Select(u => new ReceiptOutputDTO
                {
                    Id = u.Id,
                    Status = u.Status,
                    MerchantName = u.MerchantName,
                    ReceiptNumber = u.ReceiptNumber,
                    FiscalNumber = u.FiscalNumber,
                    PurchasedAt = u.PurchasedAt,
                    TotalAmount = u.TotalAmount,
                    Currency = u.Currency
                }).FirstOrDefaultAsync();

            if (receipt == null)
            {
                return null;
            }

            //receipt.Files = await _dbContext.ReceiptFiles.Where(x => x.ReceiptId == receipt.Id).ToListAsync();
            //receipt.Items = await _dbContext.ReceiptItems.Where(x => x.ReceiptId == receipt.Id).ToListAsync();

            return receipt;
        }

        public async Task<Receipt?> GetDBReceipt(Guid receiptId, Guid userId)
        {
            return await _dbContext.Receipts
                .Include(r => r.Items)
                .FirstOrDefaultAsync(x => x.Id == receiptId && x.UserId == userId);
        }

        public void RemoveItems(IEnumerable<ReceiptItem> items)
        {
            _dbContext.ReceiptItems.RemoveRange(items);
        }

        public async Task SaveChangesAsync(CancellationToken token = default)
        {
            await _dbContext.SaveChangesAsync(token);
        }

        public async Task<string?> GetRawOcrTextAsync(Guid receiptId, Guid userId)
        {
            return await _dbContext.Receipts.AsNoTracking()
                .Where(x => x.Id == receiptId && x.UserId == userId)
                .SelectMany(x => x.Files)
                .Select(u => u.RawOcrText).FirstOrDefaultAsync();
        }

        public async Task<List<ReceiptOutputDTO>> GetReceipts(Guid userId)
        {
            var receipts = await _dbContext.Receipts
                .AsNoTracking()
                .Where(x => x.UserId == userId)
                .Select(u => new ReceiptOutputDTO
                {
                    Id = u.Id,
                    Status = u.Status,
                    MerchantName = u.MerchantName,
                    ReceiptNumber = u.ReceiptNumber,
                    FiscalNumber = u.FiscalNumber,
                    PurchasedAt = u.PurchasedAt,
                    TotalAmount = u.TotalAmount,
                    Currency = u.Currency,
                }).ToListAsync();

            return receipts;
        }
        public async Task<Guid> AddReceipt(Receipt receipt)
        {
            _dbContext.Receipts.Add(receipt);
            await _dbContext.SaveChangesAsync();
            return receipt.Id;
        }
        public async Task SaveOcrTextAsync(Guid receiptId, Guid userId, string rawOcrText)
        {
            Receipt? receipt = await _dbContext.Receipts.Where(x => x.Id == receiptId && x.UserId == userId).FirstOrDefaultAsync();
            if (receipt == null)
            {
                throw new NotFoundException("The receipt wasn't found");
            }

            ReceiptFile? file = await _dbContext.ReceiptFiles.Where(x => x.ReceiptId == receiptId).FirstOrDefaultAsync();
            if (file == null)
            {
                throw new NotFoundException("The file wasn't found");
            }
            file.RawOcrText = rawOcrText;
            await _dbContext.SaveChangesAsync();
        }
        public async Task SetReceiptStatusAsync(Guid receiptId, Guid userId, ReceiptStatus status)
        {
            int result = await _dbContext.Receipts
            .Where(x => x.Id == receiptId && x.UserId == userId)
                .ExecuteUpdateAsync(u => u
                 .SetProperty(d => d.Status, status)
                 .SetProperty(d => d.ProcessingStartedAt, d => status != ReceiptStatus.Processing ? null : d.ProcessingStartedAt));


            if (result == 0)
            {
                throw new NotFoundException("The receipt wasn't found");
            }
        }
        public async Task SaveOcrResultAsync(Guid receiptId, Guid userId,Guid attemptId,  string rawOcrText)
        {
            await using (var transaction = await _dbContext.Database.BeginTransactionAsync())
            {
                var query = await _dbContext.Receipts.Where(x => x.Id == receiptId && x.UserId == userId && x.ProcessingAttemptId == attemptId && x.Status == ReceiptStatus.Processing)
                    .ExecuteUpdateAsync(r => r
                    .SetProperty(u => u.Status, ReceiptStatus.ReviewRequired)
                    .SetProperty(u => u.ProcessingAttemptId, (Guid?)null)
                    .SetProperty(u => u.ProcessingStartedAt, (DateTimeOffset?)null));

                if (query == 0)
                {
                    throw new ConflictException("Error setting ReviewRequired status");
                }

                var file = await _dbContext.ReceiptFiles.FirstOrDefaultAsync(x => x.ReceiptId == receiptId);
                if (file == null)
                {
                    throw new NotFoundException("The receipt's photo wasn't found");
                }
                file.RawOcrText = rawOcrText;
                await _dbContext.SaveChangesAsync();
                await transaction.CommitAsync();
            }
        }
        public async Task<Guid?> TryStartReceiptProcessingAsync(Guid receiptId, Guid userId)
        {
            DateTimeOffset startedAt = DateTimeOffset.UtcNow;
            Guid attemptId = Guid.NewGuid();

            var res = await _dbContext.Receipts.Where(x => 
                x.Id == receiptId && x.UserId == userId && 
                (x.Status == ReceiptStatus.Pending || x.Status == ReceiptStatus.Failed))
                .ExecuteUpdateAsync(r => r
                    .SetProperty(d => d.Status, ReceiptStatus.Processing)
                    .SetProperty(d => d.ProcessingStartedAt, startedAt)
                    .SetProperty(d => d.ProcessingAttemptId, attemptId));
            
            if (res == 1)
                return attemptId;
            return null;
        }

        public async Task<bool> TryFailReceiptProcessingAsync(Guid receiptId, Guid userId, Guid attemptId)
        {
            var res = await _dbContext.Receipts.Where(x => x.Id == receiptId && x.UserId == userId && x.ProcessingAttemptId == attemptId)
                .ExecuteUpdateAsync(r => r
                    .SetProperty(d => d.Status, ReceiptStatus.Failed)
                    .SetProperty(d => d.ProcessingAttemptId, (Guid?)null)
                    .SetProperty(d => d.ProcessingStartedAt, (DateTimeOffset?)null));
            if (res == 1) 
                return true;
            return false;
        }
    }
}
