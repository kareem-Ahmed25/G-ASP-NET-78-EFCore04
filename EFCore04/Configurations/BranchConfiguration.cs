using EFCore04.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFCore04.Configurations
{
    public class BranchConfiguration : IEntityTypeConfiguration<Branch>
    {
        public void Configure(EntityTypeBuilder<Branch> builder)
        {
            builder.HasKey(b => b.Code);
            builder.Property(b => b.Code).HasMaxLength(20);
            builder.Property(b => b.Name).IsRequired().HasMaxLength(100);
            builder.Property(b => b.Address).IsRequired().HasMaxLength(200);
            builder.Property(b => b.PhoneNumber).IsRequired().HasMaxLength(20);

            builder.HasData(
        new Branch
        {
            Code = "CAI-01",
            Name = "Cairo Main Branch",
            Address = "26 July Street, Downtown, Cairo",
            PhoneNumber = "0225780000"
        },
        new Branch
        {
            Code = "ALX-01",
            Name = "Alexandria Branch",
            Address = "Corniche Road, Smouha, Alexandria",
            PhoneNumber = "0345430000"
        },
        new Branch
        {
            Code = "GIZ-01",
            Name = "Giza Branch",
            Address = "Tahrir Street, Dokki, Giza",
            PhoneNumber = "0233370000"
        }
    );
        }

     
    }
}
