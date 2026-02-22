using GymManagment.DAL.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagment.DAL.Data.Configurations
{
    internal class PlanConfiguration:IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> bulider)
        {
            bulider.Property(p => p.Name)
                .HasColumnType("varchar")
                .HasMaxLength(50);
            bulider.Property(p => p.Description)
                .HasColumnType("varchar")
                .HasMaxLength(100);
            bulider.Property(p => p.Price)
                .HasPrecision(10, 2);


            bulider.ToTable(tb =>
            {
                tb.HasCheckConstraint("PlanValidDurationCheck", "DurationDate between 1 and 365");
            });



                
        }
    }
}
