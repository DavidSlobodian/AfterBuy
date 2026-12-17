using AfterBuy.App.DTOs.Input;
using AfterBuy.App.DTOs.Output;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AfterBuy.App.Services.ReceiptService
{
    public interface IReceiptService
    {
        Task<List<ReceiptOutputDTO>> GetReceipts(Guid userId);
        Task<ReceiptOutputDTO?> GetReceipt(Guid receiptId, Guid userId);
        //Task<(string storageKey, string contentType)> UploadPhoto(Guid userId, IFormFile photo);
        Task<Guid> CreateReceiptAsync(Guid userId, IFormFile photo);
        Task<string> RecognizeReceiptAsync(Guid receiptId, Guid userId);
        Task ConfirmReceiptAsync(Guid receiptId, Guid userId, ConfirmReceiptDTO dto);
    }
}
