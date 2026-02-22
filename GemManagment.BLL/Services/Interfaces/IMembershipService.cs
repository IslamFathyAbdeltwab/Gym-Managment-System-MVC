using GymManagment.BLL.ViewModels.MembershipViewModels;
using GymManagment.DAL.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagment.BLL.Services.Interfaces
{
    public interface IMembershipService
    {
        public IEnumerable<MembershipViewModel> GetAll();
        public Membership Get(int id);
        public bool Cancel(int id);
        public bool Create(CreateMembershipViewModel cm);
    }
}
