using AfterBuy.Api.Responses;
using AfterBuy.Api.Responses.ExceptionResponses;
using AfterBuy.App.DTOs.Input;
using AfterBuy.App.DTOs.Output;
using AfterBuy.App.DTOs.Parsing;
using AfterBuy.App.Exceptions;
using AfterBuy.App.Interfaces;
using AfterBuy.App.Services.ParsingService;
using AfterBuy.App.Services.ReceiptService;
using AfterBuy.App.Validators;
using AfterBuy.Domain.Entities;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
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
        private readonly IValidator<ConfirmReceiptDTO> _confirmValid;
        public ReceiptController(IReceiptService receiptSrc, IOcrService ocr, IParsingService parsingSrvc, IValidator<ConfirmReceiptDTO> confirmValid)
        {
            _receiptService = receiptSrc;   
            _parsingService = parsingSrvc;
            _confirmValid = confirmValid;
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
        [HttpPut("confirm")]
        public async Task<IActionResult> ConfirmReceipt(Guid receiptId, ConfirmReceiptDTO dto)
        {
            var validationResult = await _confirmValid.ValidateAsync(dto);
            if(!validationResult.IsValid)
            {
                throw new BadRequestException(string.Join("; ", validationResult.Errors.Select(x => x.ErrorMessage)));
            }

            if(!TryGetUserId(out var userId))
            {
                return Unauthorized();
            }

            await _receiptService.ConfirmReceiptAsync(receiptId, userId, dto);
            return Ok(ApiResponse<object>.Ok(null));
        }
        private bool TryGetUserId(out Guid userId)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(userIdClaim, out userId);
        }
    }
}
