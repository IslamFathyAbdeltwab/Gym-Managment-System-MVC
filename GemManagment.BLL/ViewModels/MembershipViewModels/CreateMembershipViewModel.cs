using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagment.BLL.ViewModels.MembershipViewModels
{
    public class CreateMembershipViewModel
    {
        public int memberId { get; set; }
        public int planId { get; set; }
        public DateTime startDate { get; set; }= DateTime.Now;
        public DateTime endDate { get; set; }
    }
}
