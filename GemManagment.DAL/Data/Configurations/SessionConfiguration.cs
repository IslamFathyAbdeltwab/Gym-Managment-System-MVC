using GymManagment.DAL.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagment.DAL.Data.Configurations
{
    internal class SessionConfiguration:IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> bulider)
        {
            bulider.ToTable(tb =>
            {
                tb.HasCheckConstraint("SessionCapacityCheck", "Capacity Between 1 and 25");
                tb.HasCheckConstraint("SessionEndDateCheck", "EndDate > StartDate");

            });
            bulider.HasOne(s => s.Category)
          .WithMany(c => c.Sessions)
          .HasForeignKey(s => s.CategoryId)
          .OnDelete(DeleteBehavior.Restrict);

            bulider.HasOne(s => s.Trainer)
           .WithMany(t => t.Sessions)
           .HasForeignKey(s => s.TrainerId)
           .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
