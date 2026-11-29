using EFCore04.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFCore04.Configurations
{
    public class ManagerConfiguration : IEntityTypeConfiguration<Manager>
    {
        public void Configure(EntityTypeBuilder<Manager> builder)
        {
            builder.HasKey(m => m.Id);
            builder.Property(m => m.FullName).IsRequired().HasMaxLength(100);
            builder.Property(m => m.Email).IsRequired().HasMaxLength(100);
            builder.Property(m => m.PhoneNumber).IsRequired().HasMaxLength(20);

            builder.HasOne(m => m.Branch)
                   .WithOne(b => b.Manager)
                   .HasForeignKey<Manager>(m => m.BranchCode)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasData(
        new Manager
        {
            Id = 1,
            FullName = "Khaled Mansour",
            Email = "khaled.mansour@nationalbank.com",
            PhoneNumber = "01012345678",
            HireDate = new DateTime(2018, 3, 15),
            BranchCode = "CAI-01"
        },
        new Manager
        {
            Id = 2,
            FullName = "Salma Hassan",
            Email = "salma.hassan@nationalbank.com",
            PhoneNumber = "01123456789",
            HireDate = new DateTime(2020, 7, 1),
            BranchCode = "ALX-01"
        },
        new Manager
        {
            Id = 3,
            FullName = "Omar Fathy",
            Email = "omar.fathy@nationalbank.com",
            PhoneNumber = "01234567890",
            HireDate = new DateTime(2021, 11, 20),
            BranchCode = "GIZ-01"
        }
    );

        }
    }
}
