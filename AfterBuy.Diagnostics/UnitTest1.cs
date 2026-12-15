using AfterBuy.App.Interfaces;
using AfterBuy.Infrastructure.Parsing;
using Xunit.Abstractions;
using Xunit.Sdk;

namespace AfterBuy.Diagnostics
{
    public class UnitTest1
    {

        private readonly IComfyItemsParser _parser;
        private readonly IGenericReceiptParser _generic;
        private readonly ITestOutputHelper _output;

        public UnitTest1(ITestOutputHelper output)
        {
            _generic = new GenericReceiptParser();
            _parser = new ComfyItemsParser(_generic);
            _output = output;
        }
        [Fact]
        public void Parse_RealComfyReceipt_Diagnostic()
        {
            string rawOcr = "COMFY©\n\n108 \"КОнеї трєи:;Ї:вгязин “CONFY\"\nN,\nНІПРОВСЬКА HABGPEXHA. BYA.33\nВУ- ЗБ2ів .3\n\nA 409H03764 oH 300027661 8\nї Опаратор 1 Kaca 01\n\nевом g те є\n\n1209505 -» Redni 4Х 2/166B Pink\nXisoni Сивртеон 3519,\nі 5955 -> Бонусне накопичування l:g\n\nnfy bouy\n« 152 2 Kam Яктивацчия Confy Snu‘\n\n........................................\n\nГотівка 3606.00\nРешта -50.00\nllttllt!‘tt(llllttl}llltllllllx\n\nВидача\n\n1209585 -» l' шм 4X 2/1668\nPink Xisont CMapTEOH\n5555 -> 1= Бонусне накопичува\n\nння Confy Бонус\n152 -> 1s Карта йктивацня Соп\n\nfy Бонус\nxtttl!!llltl‘llll!llllllltt‘:g:\n\nRoxyment & UKIF3-0026 за 30.\ngot‘tma карта М 29300636281 508 M\n1 дівнт:\n\n000002223 00028 30.08.2017 15:42\nсІсКальний UYEK DY\n\n \n";
            // 1. Встав реальний OCR-текст чека

            var dto = _parser.Parse(rawOcr);
            // 2. Виклич _parser.Parse(rawOcrText)
            _output.WriteLine("========== RAW OCR ==========");
            _output.WriteLine(rawOcr);

            var blocks = _parser.ExtractItemBlocks(rawOcr);

            _output.WriteLine($"BLOCKS COUNT: {blocks.Count}");

            for (int i = 0; i < blocks.Count; i++)
            {
                _output.WriteLine($"\n========== BLOCK #{i + 1} ==========");
                _output.WriteLine($"[{blocks[i]}]");

                var item = _parser.ParseItemBlock(blocks[i]);

                _output.WriteLine($"Name: [{item?.Name ?? "null"}]");
                _output.WriteLine($"TotalPrice: [{item?.TotalPrice}]");
            }
            // 3. Виведи отримані дані
            _output.WriteLine($"PurchasedAt: {dto.PurchasedAt}");
            _output.WriteLine($"FiscalNumber: {dto.FiscalNumber ?? "null"}");
            _output.WriteLine($"TotalAmount: {dto.TotalAmount}");
            _output.WriteLine($"Items.Count: {dto.Items.Count}");

            for (int i = 0; i < dto.Items.Count; i++)
            {
                var item = dto.Items[i];

                _output.WriteLine($"ITEM #{i + 1}");
                _output.WriteLine($"Name: {item.Name}");
                _output.WriteLine($"TotalPrice: {item.TotalPrice}");
            }
        }
    }
}
