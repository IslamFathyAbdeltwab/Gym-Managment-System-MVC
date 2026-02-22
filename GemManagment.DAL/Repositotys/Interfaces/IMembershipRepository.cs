using GymManagment.DAL.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagment.DAL.Repositotys.Interfaces
{
    public interface IMembershipRepository:IGenericRepository<Membership>
    {
        public IEnumerable<Membership> GetAll_Include_Plan_Member();
    }
}
