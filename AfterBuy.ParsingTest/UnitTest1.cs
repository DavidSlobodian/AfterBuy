using AfterBuy.App.DTOs.Parsing;
using AfterBuy.App.Interfaces;
using AfterBuy.Domain.Entities;
using AfterBuy.Infrastructure.Parsing;
using System.Globalization;

namespace AfterBuy.ParsingTest
{
    public class UnitTest1
    {
        private readonly IComfyItemsParser _parser;
        private readonly IGenericReceiptParser _generic;
        public UnitTest1()
        {
            _generic = new GenericReceiptParser();
            _parser = new ComfyItemsParser(_generic);
        }

        [Fact]
        public void ParseItems_ShouldReturnThreeItems()
        {
            // Arrange
            string rawOcrText = """
                COMFY
                25.11.2026 14:32
                1209585 -> Redmi 4X 2/16GB Pink
                Xiaomi Смартфон 3519.45 A
                5555 -> Бонусне накопичування Comfy
                Бонус 35,55 A
                152 -> Карта Активація Comfy
                Бонус 1.00 A
                ДО СПЛАТИ: 3556.00
                ЧЕК № 0000456789
                
                """;

            // Act
            ParsedReceiptDTO receipt = _parser.Parse(rawOcrText);

            // Assert
            Assert.Equal("0000456789", receipt.FiscalNumber);
            Assert.Equal(new DateTimeOffset(2026, 11, 25, 14, 32, 0, TimeSpan.FromHours(2)), receipt.PurchasedAt);
            Assert.Equal(3556.00m, receipt.TotalAmount);
            Assert.Equal(3, receipt.Items.Count);
            Assert.Equal(3519.45m, receipt.Items[0].TotalPrice);
            Assert.Equal(35.55m, receipt.Items[1].TotalPrice);
            Assert.Equal(1.00m, receipt.Items[2].TotalPrice);
        }

    }
}
