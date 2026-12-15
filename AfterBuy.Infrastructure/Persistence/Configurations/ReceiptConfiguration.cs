using AfterBuy.Domain.Entities;
using AfterBuy.Domain.Enums;
using AfterBuy.App.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AfterBuy.Infrastructure.Persistence.Configurations
{
    public class ReceiptConfiguration : IEntityTypeConfiguration<Receipt>
    {
        public void Configure(EntityTypeBuilder<Receipt> builder)
        {
            builder.HasOne<User>()
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new { x.UserId, x.PurchasedAt })
                .IsDescending(false, true);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.MerchantName)
                .HasColumnType("varchar(255)");

            builder.Property(x => x.ReceiptNumber)
                .HasColumnType("varchar(200)");

            builder.Property(x => x.FiscalNumber)
                .HasColumnType("varchar(200)");

            builder.Property(x => x.TotalAmount)
                .HasPrecision(12, 2);

            builder.Property(x => x.Currency)
                .HasColumnType("varchar(3)");

            builder.Property(x => x.Status)
                .HasColumnType("varchar(30)")
                .HasConversion<string>();

        }
    }
}
