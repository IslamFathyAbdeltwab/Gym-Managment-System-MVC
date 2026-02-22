using GemManagment.DAL.Entites;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagment.DAL.Entites
{
    public class Plan:BaseEntity<int>
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; }=null!;
        public int DurationDate { get; set; }
        public Decimal Price { get; set; }
        public bool IsActive { get; set; }
        ICollection<Membership> memberships { get; set; }

    }
}
