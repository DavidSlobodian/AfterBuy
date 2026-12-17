using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AfterBuy.App.DTOs.Input;
using FluentValidation;

namespace AfterBuy.App.Validators
{
    public class ReceiptConfirmationValidator : AbstractValidator<ConfirmReceiptDTO>
    {

        public ReceiptConfirmationValidator()
        {
            RuleFor(x => x.MerchantName)
                .NotEmpty()
                .WithMessage("Merchant name is required")
                .MaximumLength(150)
                .WithMessage("Merchant name is too long");

            RuleFor(x => x.ReceiptNumber)
                .MaximumLength(70)
                .WithMessage("Receipt number is too long");

            RuleFor(x => x.FiscalNumber)
                .MaximumLength(70)
                .WithMessage("Fiscal number is too long");

            RuleFor(x => x.PurchasedAt)
                .Must(date =>
                    !date.HasValue ||
                    date.Value <= DateTimeOffset.UtcNow)
                .WithMessage("Purchase date cannot be in the future");

            RuleFor(x => x.TotalAmount)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Total amount cannot be negative");

            RuleFor(x => x.Items)
                .NotNull()
                .WithMessage("Items collection cannot be null");

            RuleForEach(x => x.Items)
                .ChildRules(item =>
                {
                    item.RuleFor(x => x.Name)
                        .NotEmpty()
                        .WithMessage("Item name is required");

                    item.RuleFor(x => x.Quantity)
                        .GreaterThan(0)
                        .WithMessage("Quantity must be greater than 0");

                    item.RuleFor(x => x.UnitPrice)
                        .GreaterThanOrEqualTo(0)
                        .WithMessage("Unit price cannot be negative");

                    item.RuleFor(x => x.TotalPrice)
                        .GreaterThanOrEqualTo(0)
                        .WithMessage("Total price cannot be negative");
                });
        }

    }
}
