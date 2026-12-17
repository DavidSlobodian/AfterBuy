using AfterBuy.App.DTOs.Input;
using AfterBuy.App.DTOs.Output;
using AfterBuy.App.Exceptions;
using AfterBuy.App.Interfaces;
using AfterBuy.Domain.Entities;
using AfterBuy.Domain.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mime;
using System.Text;
using System.Threading.Tasks;

namespace AfterBuy.App.Services.ReceiptService
{
    public class ReceiptService : IReceiptService
    {
        const long maxFileSize = 10 * 1024 * 1024;
        private static readonly Dictionary<string, List<byte[]>> AllowedMagicBytes = new() 
        {
            {
                "image/jpeg", new List<byte[]>
                {
                    new byte[] { 0xFF, 0xD8, 0xFF, 0xE0 }, // JPEG JFIF
                    new byte[] { 0xFF, 0xD8, 0xFF, 0xE1 }, // JPEG EXIF
                    new byte[] { 0xFF, 0xD8, 0xFF, 0xE2 }, // JPEG SPIFF
                    new byte[] { 0xFF, 0xD8, 0xFF, 0xEE }  // JPEG COMMENT
                }
            },
            {
                "image/png", new List<byte[]>
                {
                    new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A } // .PNG
                }
            },
            {
                "image/webp", new List<byte[]>
                {
                    // WebP requires checking "RIFF" at positions 0-3 and "WEBP" at positions 8-11
                    new byte[] { 0x52, 0x49, 0x46, 0x46, 0x57, 0x45, 0x42, 0x50 }
                }
            }
        };

        private readonly IReceiptRepos _receiptRepos;
        private readonly IFileStorageRepos _fileRepos;
        private readonly ILogger<ReceiptService> _logger;
        private readonly IOcrService _ocrService;
        public ReceiptService(IReceiptRepos repos, IFileStorageRepos fileRepos, ILogger<ReceiptService> logger, IOcrService ocrService)
        {
            _receiptRepos = repos;
            _fileRepos = fileRepos;
            _logger = logger;
            _ocrService = ocrService;
        }
        public async Task<ReceiptOutputDTO?> GetReceipt(Guid receiptId, Guid userId)
        {
            var receipt = await _receiptRepos.GetReceipt(receiptId, userId);
            if (receipt == null)
            {
                throw new NotFoundException("Receipt or user id is invalid");
            }
            return receipt;
        }

        public async Task<List<ReceiptOutputDTO>> GetReceipts(Guid userId)
        {
            var receipts = await _receiptRepos.GetReceipts(userId);
            return receipts;
        }

        public async Task<Guid> CreateReceiptAsync(Guid userId, IFormFile photo)
        {
            var storageKey = await UploadPhoto(userId, photo);
            Receipt receipt = new()
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Status = Domain.Enums.ReceiptStatus.Pending,
                Currency = "",
                FiscalNumber = "",
                MerchantName = "",
                ReceiptNumber = default,
                TotalAmount = 0,
                CreatedAt = DateTime.UtcNow
            };
            ReceiptFile file = new()
            {
                Id = Guid.NewGuid(),
                ReceiptId = receipt.Id,
                FileName = Path.GetFileName(storageKey.storageKey),
                ContentType = photo.ContentType,
                SizeBytes = photo.Length,
                StorageKey = storageKey.storageKey,
                CreatedAt = DateTime.UtcNow
            };
            try
            {
                receipt.Files.Add(file);
                await _receiptRepos.AddReceipt(receipt);
            }
            catch (Exception ex)
            {
                try
                {
                    _fileRepos.DeleteFile(storageKey.storageKey);
                }
                catch(Exception cleanupEx)
                {
                    _logger.LogError(cleanupEx, $"Error deleting file: {storageKey.storageKey}", storageKey.storageKey);
                }
                throw;
            }
            return receipt.Id;

        }

        public async Task<string> RecognizeReceiptAsync(Guid receiptId, Guid userId)
        {
            string? ocr = await _receiptRepos.GetRawOcrTextAsync(receiptId, userId);
            if (ocr == null)
            {
                string? storageKey = await _receiptRepos.GetReceiptStorageKeyAsync(receiptId, userId);
                if (storageKey == null)
                {
                    throw new NotFoundException("StorageKey wasn't found");
                }

                Guid? processingId = await _receiptRepos.TryStartReceiptProcessingAsync(receiptId, userId);
                if (processingId == null)
                    throw new ConflictException("Receipt is already processing or cannot be processed in its current status");

                try
                {
                    using var stream = _fileRepos.OpenReadStream(storageKey);
                    string ocrText = _ocrService.Recognize(stream);
                    ocr = ocrText;
                }
                catch (Exception)
                {
                    try
                    {
                        bool failed = await _receiptRepos.TryFailReceiptProcessingAsync(receiptId, userId, processingId.Value);

                        if (!failed)
                        {
                            _logger.LogWarning($"OCR attempt {processingId} is no longer active for receipt {receiptId}");
                        }
                    }
                    catch (Exception statusEx)
                    {
                        _logger.LogError(
                            statusEx,
                            "Failed to update receipt status for {ReceiptId}",
                            receiptId);
                    }

                    throw;
                }

                await _receiptRepos.SaveOcrResultAsync(receiptId, userId, processingId.Value, ocr);
            }
            return ocr;
        }
        private async Task<(string storageKey, string contentType)> UploadPhoto(Guid userId, IFormFile photo)
        {
            var validated = ValidateImage(photo);

            string extension = validated.extension;
            string storageKey;

            using (var stream = photo.OpenReadStream())
            {
                storageKey = await _fileRepos.SaveAsync(stream, extension);
            }
            return (storageKey, validated.contentType);
        }
        private (string contentType, string extension) ValidateImage(IFormFile file)
        {
            const int maxBytesToRead = 12;
            byte[] headerBytes = new byte[maxBytesToRead];
            int bytesRead = 0;

            if (file == null || file.Length == 0)
            {
                throw new BadRequestException("Unable to load photo");
            }

            if (file.Length > maxFileSize)
                throw new BadRequestException("The file size exceeds 10MB limit");

            using (var stream = file.OpenReadStream())
            {
                using var reader = new BinaryReader(stream);
                bytesRead = reader.Read(headerBytes, 0, maxBytesToRead);

                stream.Position = 0;

                if (bytesRead < 4)
                    throw new BadRequestException("Unsupported image format");
            }

            //Check PNG, JPG
            foreach (var (contentType, signatures) in AllowedMagicBytes)
            {
                if (contentType == "image/webp")
                    continue;

                foreach (var signature in signatures)
                {
                    if (bytesRead >= signature.Length &&
                        headerBytes.Take(signature.Length).SequenceEqual(signature))
                    {
                        string extension = contentType switch
                        {
                            "image/jpeg" => "jpg",
                            "image/png" => "png",
                            _ => throw new BadRequestException("Unsupported image format")
                        };

                        return (contentType, extension);
                    }
                }
            }

            //Check WEBp
            if (bytesRead >= 12)
            {
                bool isRiff = headerBytes[0] == 0x52 && headerBytes[1] == 0x49 && headerBytes[2] == 0x46 && headerBytes[3] == 0x46;
                bool isWebp = headerBytes[8] == 0x57 && headerBytes[9] == 0x45 && headerBytes[10] == 0x42 && headerBytes[11] == 0x50;

                if (isRiff && isWebp)
                {
                    return ("image/webp", "webp");
                }
            }
            throw new BadRequestException("The allowed formats: JPG, PNG, WebP");
        }
        public async Task ConfirmReceiptAsync(Guid receiptId, Guid userId, ConfirmReceiptDTO dto)
        {
            Receipt? receipt = await _receiptRepos.GetDBReceipt(receiptId, userId) 
                ?? throw new NotFoundException("The receipt wasn't found");
            
            receipt.MerchantName = dto.MerchantName;
            receipt.FiscalNumber = dto.FiscalNumber;
            receipt.ReceiptNumber = dto.ReceiptNumber;
            receipt.TotalAmount = dto.TotalAmount;
            receipt.PurchasedAt = dto.PurchasedAt?.ToUniversalTime();
            receipt.Status = ReceiptStatus.Confirmed;

            _receiptRepos.RemoveItems(receipt.Items);
            receipt.Items.Clear();

            foreach (var item in dto.Items)
            {
                receipt.Items.Add(new()
                {
                    Id = Guid.NewGuid(),
                    Name = item.Name,
                    Quantity = item.Quantity,
                    ReceiptId = receipt.Id,
                    TotalPrice = item.TotalPrice,
                    UnitPrice = item.UnitPrice,
                    CreatedAt = DateTimeOffset.UtcNow
                });
            }

            await _receiptRepos.SaveChangesAsync();
        }
    }
}
