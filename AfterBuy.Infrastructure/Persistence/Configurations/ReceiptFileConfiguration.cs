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
    public class ReceiptFileConfiguration : IEntityTypeConfiguration<ReceiptFile>
    {
        public void Configure(EntityTypeBuilder<ReceiptFile> builder)
        {
            builder.HasKey(x => x.Id);
           
            builder.HasOne(x => x.Receipt)
                .WithMany(u => u.Files)
                .HasForeignKey(x => x.ReceiptId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(x => x.StorageKey)
                .HasColumnType("varchar(500)");

            builder.Property(x => x.FileName)
                .HasColumnType("varchar(255)");

            builder.Property(x => x.ContentType)
                .HasColumnType("varchar(100)");

            builder.Property(x => x.RawOcrText)
                .HasColumnType("text");
        }
    }
}
