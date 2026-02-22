using GymManagment.DAL.Data.Contexts;
using GymManagment.DAL.Entites;
using GymManagment.DAL.Repositotys.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagment.DAL.Repositotys.Classes
{
    public class MembershipRepository(GymDbContext context) : GenaricRepository<Membership>(context), IMembershipRepository
    {
        private readonly GymDbContext context = context;

        public IEnumerable<Membership> GetAll_Include_Plan_Member()
        {
            var memberships = context.Memberships.Include(ms => ms.Plan).Include(ms => ms.Member).ToList();
            return memberships;
        }
   
    }
}
