using GymManagment.DAL.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace GymManagment.DAL.Data.Configurations
{
    public class FinanceConfiguration : IEntityTypeConfiguration<Finance>
    {


        
            public void Configure(EntityTypeBuilder<Finance> builder)
        {
            // Table name (optional)
            builder.ToTable("Finance");

            // Primary Key
            builder.HasKey(f => f.Id);

            // Relationship: Finance → Membership (many-to-one)
            builder.HasOne(f => f.Membership)
                   .WithMany() // If Membership does not have collection of FinanceRecords
                   .HasForeignKey(f => f.MembershipId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Properties configuration
            builder.Property(f => f.Amount)
                   .HasColumnType("decimal(18,2)")
                   .IsRequired();

            builder.Property(f => f.DateReceived)
                   .IsRequired();

            builder.Property(f => f.Month)
                   .IsRequired();

            builder.Property(f => f.Year)
                   .IsRequired();
        }
    }
    
}
