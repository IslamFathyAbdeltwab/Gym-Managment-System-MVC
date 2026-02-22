using GymManagment.DAL.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagment.DAL.Data.Configurations
{
    internal class GymUserConfiguration<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(u => u.Name).HasColumnType("varchar")
                   .HasMaxLength(50);
            builder.Property(u => u.Email).HasColumnType("varchar")
                   .HasMaxLength(100);
            builder.Property(u=>u.Phone).HasColumnType("varchar")
                   .HasMaxLength(11);
            builder.ToTable(tb =>
            {
                tb.HasCheckConstraint("GymUserValidEmailCheck", "Email Like '_%@_%._%'");
                tb.HasCheckConstraint("GymUserValidPhoneCheck", "Phone Like '01%' and Phone Not Like '%[0-9]%' ");
            });
            builder.HasIndex(u => u.Email).IsUnique();
            builder.HasIndex(u=>u.Phone).IsUnique();

            builder.OwnsOne(u => u.Address, AddressBulider =>
            {
                AddressBulider.Property(x=>x.Street)
                .HasColumnType("Street")
                .HasColumnType("varchar")
                .HasMaxLength (30);

                AddressBulider.Property(x => x.City)
                .HasColumnType("City")
                .HasColumnType("varchar")
                .HasMaxLength(30);

                AddressBulider.Property(x => x.BulidingNumber)
                .HasColumnName("BulidingNumber");

            });
         


        }
    }
}
