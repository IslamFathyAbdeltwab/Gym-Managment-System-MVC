using GemManagment.DAL.Entites;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagment.DAL.Entites
{
    public class MemberSession:BaseEntity<int>
    {
        //BookingDate use createat from base entity so configure it to chagename to Bookingdate
        public bool IsAttended { get; set; }
        public Member Member { get; set; } = null!;
        public int MemberId { get; set; }
        public Session Session { get; set; } = null!;   
        public int SessionId { get; set; }
    }
}
