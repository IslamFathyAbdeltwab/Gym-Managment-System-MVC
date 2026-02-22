using GymManagment.DAL.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagment.DAL.Data.Configurations
{
    internal class HealthRecordConfiguration:IEntityTypeConfiguration<HealthRecord>
    {
        public void Configure(EntityTypeBuilder<HealthRecord> bulider)
        {
            bulider.ToTable("Members"); // SAME TABLE

            bulider.HasKey(h => h.Id);

            bulider.HasOne(h => h.Member)
                   .WithOne(m => m.HealthRecord)
                   .HasForeignKey<HealthRecord>(h => h.Id);

            bulider.Ignore(h => h.CreatedAt);
            bulider.Ignore(h => h.UpdatedAt);


        }
    }
}
