using AfterBuy.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AfterBuy.Infrastructure.Persistence.Configurations
{
    public class ReceiptItemConfiguration : IEntityTypeConfiguration<ReceiptItem>
    {
        public void Configure(EntityTypeBuilder<ReceiptItem> builder)
        {
            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.Receipt)
                .WithMany(u => u.Items)
                .HasForeignKey(x => x.ReceiptId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(x => x.Name)
                .HasColumnType("varchar(500)");

            builder.Property(x => x.Quantity)
                .HasPrecision(12, 3);

            builder.Property(x => x.UnitPrice)
                .HasPrecision(12, 2);

            builder.Property(x => x.TotalPrice)
                .HasPrecision(12, 2);
        }
    }
}
