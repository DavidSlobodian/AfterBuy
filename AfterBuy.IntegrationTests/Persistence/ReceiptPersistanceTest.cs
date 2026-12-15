using AfterBuy.Domain.Entities;
using AfterBuy.App.Identity;
using AfterBuy.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit.Sdk;

namespace AfterBuy.IntegrationTests.Persistence
{
    public class ReceiptPersistanceTest
    {
        private readonly DbContextOptions<AfterBuyDbContext> _options;
        private Guid receiptId;
        private Guid userId;

        public ReceiptPersistanceTest()
        {
            var connectionString = "Host=localhost;Port=5432;Database=afterbuy_test;Username=postgres;Password=password";


            _options = new DbContextOptionsBuilder<AfterBuyDbContext>()
                .UseNpgsql(connectionString)
                .Options;
        }
        [Fact]
        public async Task SaveReceipt_WithItems_ShouldPersistCorrectly()
        {
            try
            {
                await using (var dbContext = new AfterBuyDbContext(_options))
                {
                    User user = new()
                    {
                        Id = Guid.NewGuid(),
                        CreatedAt = DateTimeOffset.UtcNow,
                        DisplayName = "Test",
                        Email = "test@gmail.com",
                        EmailConfirmed = true,
                        UserName = "Test",
                        AccessFailedCount = 0,
                        LockoutEnabled = false,
                        TwoFactorEnabled = false,
                        PhoneNumber = "+380123457891",
                        PhoneNumberConfirmed = true
                    };
                    userId = user.Id;
                    Receipt receipt = new()
                    {
                        Id = Guid.NewGuid(),
                        MerchantName = "Test",
                        Currency = "UAH",
                        TotalAmount = 250,
                        Status = Domain.Enums.ReceiptStatus.Confirmed,
                        UserId = user.Id,
                        CreatedAt = DateTimeOffset.UtcNow
                    };
                    receiptId = receipt.Id;
                    ReceiptItem item1 = new()
                    {
                        Id = Guid.NewGuid(),
                        ReceiptId = receipt.Id,
                        Name = "Milk",
                        Quantity = 2,
                        UnitPrice = 50,
                        TotalPrice = 100
                    };
                    ReceiptItem item2 = new()
                    {
                        Id = Guid.NewGuid(),
                        ReceiptId = receipt.Id,
                        Name = "Coffee",
                        Quantity = 1,
                        UnitPrice = 150,
                        TotalPrice = 150
                    };


                    dbContext.Users.Add(user);
                    dbContext.Receipts.Add(receipt);
                    dbContext.ReceiptItems.Add(item1);
                    dbContext.ReceiptItems.Add(item2);
                    await dbContext.SaveChangesAsync();
                }

                await using (var dbContext = new AfterBuyDbContext(_options))
                {
                    Receipt receipt = await dbContext.Receipts.AsNoTracking().Include(u => u.Items).FirstAsync(x => x.Id == receiptId);
                    Assert.Equal(receiptId, receipt.Id);
                    Assert.Equal("Test", receipt.MerchantName);
                    Assert.Equal(250, receipt.TotalAmount);
                    Assert.Equal("UAH", receipt.Currency);
                    Assert.Equal(Domain.Enums.ReceiptStatus.Confirmed, receipt.Status);
                    Assert.Equal(2, receipt.Items.Count);
                    Assert.Equal(2, receipt.Items.First(x => x.Name == "Milk").Quantity);
                    Assert.Equal(100, receipt.Items.First(x => x.Name == "Milk").TotalPrice);
                    Assert.Equal(1, receipt.Items.First(x => x.Name == "Coffee").Quantity);
                    Assert.Equal(150, receipt.Items.First(x => x.Name == "Coffee").TotalPrice);
                }
            }
            finally
            {
                await using (var dbContext = new AfterBuyDbContext(_options))
                {
                    User? user = await dbContext.Users.FirstOrDefaultAsync(x => x.Id ==  userId);
                    if(user != null)
                    {
                        dbContext.Remove(user);
                    }
                    Receipt? receipt = await dbContext.Receipts.FirstOrDefaultAsync(x => x.Id == receiptId);
                    if (receipt != null)
                    {
                        dbContext.Remove(receipt);
                    }
                    await dbContext.SaveChangesAsync();
                }
            }
        }
    }
}
