using GymManagment.DAL.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagment.DAL.Data.Configurations
{
    internal class MemberShipConfiguration : IEntityTypeConfiguration<Membership>
    {
        public void Configure(EntityTypeBuilder<Membership> builder)
        {
            builder.Property(m => m.CreatedAt)
                 .HasColumnName("StartDate")
                 .HasDefaultValueSql("GETDATE()");
            //builder.HasKey(m => new { m.MemberId, m.PlanId, m.CreatedAt });
            builder.HasKey(m=>m.Id);


        }
    }
}
