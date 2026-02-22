using GymManagment.DAL.Data.Contexts;
using GymManagment.DAL.Entites;
using GymManagment.DAL.Repositotys.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagment.DAL.Repositotys.Classes
{
    public class MemberRepository : GenaricRepository<Member>, IMemberRepository
    {
        readonly GymDbContext context;

        //ask clr for create the object ; so must tell it ;
        public MemberRepository(GymDbContext _context):base(_context)
        {
            context = _context;
        }

       
    }
}
