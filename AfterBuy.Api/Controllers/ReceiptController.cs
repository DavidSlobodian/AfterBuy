using AfterBuy.Api.Responses;
using AfterBuy.Api.Responses.ExceptionResponses;
using AfterBuy.App.DTOs.Input;
using AfterBuy.App.DTOs.Output;
using AfterBuy.App.DTOs.Parsing;
using AfterBuy.App.Interfaces;
using AfterBuy.App.Services.ParsingService;
using AfterBuy.App.Services.ReceiptService;
using AfterBuy.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AfterBuy.Api.Controllers
{
    [Route("api/receipts")]
    [ApiController]
    [Authorize]
    public class ReceiptController : ControllerBase
    {
        private readonly IReceiptService _receiptService;
        private readonly IParsingService _parsingService;
        public ReceiptController(IReceiptService receiptSrc, IOcrService ocr, IParsingService parsingSrvc)
        {
            _receiptService = receiptSrc;   
            _parsingService = parsingSrvc;
        }
        [HttpGet("{receiptId:guid}")]
        [ProducesResponseType(typeof(ApiResponse<ReceiptOutputDTO>), 200)]
        [ProducesResponseType(typeof(NotFoundExcResponse), 404)]
        public async Task<IActionResult> GetReceipt(Guid receiptId)
        {
            if(!TryGetUserId(out var userId))
            {
                return Unauthorized();
            }
            var res = await _receiptService.GetReceipt(receiptId, userId);
            return Ok(ApiResponse<ReceiptOutputDTO>.Ok(res));
        }

        [HttpGet("receipts")]
        [ProducesResponseType(typeof(ApiResponse<List<ReceiptOutputDTO>>), 200)]
        public async Task<IActionResult> GetReceipts()
        {
            if (!TryGetUserId(out var userId))
            {
                return Unauthorized();
            }
            var res = await _receiptService.GetReceipts(userId);
            return Ok(ApiResponse<List<ReceiptOutputDTO>>.Ok(res));
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateReceipt([FromForm] IFormFile receiptPhoto)
        {
            if (!TryGetUserId(out var userId))
            {
                return Unauthorized();
            }
            return Ok(await _receiptService.CreateReceiptAsync(userId, receiptPhoto));
        }
        [HttpPost("recognize")]
        public async Task<IActionResult> RecognizeText(Guid receiptId)
        {
            if(!TryGetUserId(out var userId))
            {
                return Unauthorized();
            }

            return Ok(ApiResponse<string>.Ok(await _receiptService.RecognizeReceiptAsync(receiptId, userId)));
        }
        [HttpPost("parse")]
        public async Task<IActionResult> ParseReceipt(Guid receiptId)
        {
            if(!TryGetUserId(out var userId))
            {
                return Unauthorized();
            }
            return Ok(ApiResponse<ParsedReceiptDTO>.Ok(await _parsingService.ParseReceiptAsync(receiptId, userId)));
        }
        private bool TryGetUserId(out Guid userId)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(userIdClaim, out userId);
        }
    }
}
