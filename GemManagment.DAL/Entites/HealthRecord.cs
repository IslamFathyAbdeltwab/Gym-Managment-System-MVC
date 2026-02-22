using GemManagment.DAL.Entites;
using GymManagment.DAL.Entites.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagment.DAL.Entites
{
    public class HealthRecord:BaseEntity<int>
    {
        public decimal Height { get; set; }
        public decimal Weight { get; set; }
        public string BloodType { get; set; }
        public string? Note { get; set; }

        public Member Member { get; set; } = null!;

    }
}
