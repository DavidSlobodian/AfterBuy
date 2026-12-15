using AfterBuy.App.Exceptions;
using AfterBuy.App.Interfaces;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tesseract;

namespace AfterBuy.Infrastructure.Repository
{
    public class OcrService : IOcrService
    {
        private readonly IConfiguration _configuration;
        public OcrService(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public string Recognize(Stream imageStream)
        {
            using var ms = new MemoryStream();
            imageStream.CopyTo(ms);
            byte[] bytes = ms.ToArray();

            using var tesseract = new TesseractEngine(@"C:\Users\david\Documents\CV\AfterBuy\AfterBuy.Api\tessdata", "eng+ukr", EngineMode.Default);
            using var pix = Pix.LoadFromMemory(bytes);

            if (pix == null)
            {
                throw new BadRequestException("failed to parse data");
            }

            using var page = tesseract.Process(pix);
            string resultText = page.GetText();

            return resultText;
        }
    }
}
