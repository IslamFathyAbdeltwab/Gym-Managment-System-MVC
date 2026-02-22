using GemManagment.DAL.Entites;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagment.DAL.Entites
{
    public class Membership:BaseEntity<int>
    {
        //startdate will deal as created by come from base entity
        public DateTime EndDate { get; set; }
        //computed readonly prop
        public string Status 
        {
            get 
            {
                if (EndDate <= DateTime.Now) return "Expired";
                else return "Active";
            }
        }
        public Member Member { get; set; } = null!;
        public int MemberId { get; set; }
        public Plan Plan { get; set; }=null!;
        public int PlanId { get; set; }
        
    }
}
