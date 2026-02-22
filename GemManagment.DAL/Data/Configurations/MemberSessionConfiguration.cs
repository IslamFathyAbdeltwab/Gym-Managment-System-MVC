using GymManagment.DAL.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagment.DAL.Data.Configurations
{
    internal class MemberSessionConfiguration : IEntityTypeConfiguration<MemberSession>
    {
        public void Configure(EntityTypeBuilder<MemberSession> builder)
        {
            builder.HasKey(ms => new { ms.SessionId, ms.MemberId });
            builder.Ignore(ms => ms.Id);
            builder.Property(ms => ms.CreatedAt)
                .HasColumnName("BookingDate");
               
        }
    }
}
