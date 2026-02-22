using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagment.DAL.Entites
{
    public class Member:GymUser
    {
        //public DateOnly JoinDate { get; set; } created at base Entity
        public string Photo { get; set; } = null!;
        public HealthRecord HealthRecord { get; set; } = null!;
        public ICollection<Membership> Memberships { get; set; } = null!;
        public ICollection<MemberSession> MemberSessions { get; set; } = null!;
    }
}
