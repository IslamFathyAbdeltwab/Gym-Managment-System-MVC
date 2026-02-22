using GymManagment.DAL.Data.Contexts;
using GymManagment.DAL.Entites;
using GymManagment.DAL.Repositotys.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagment.DAL.Repositotys.Classes
{
    public class SessionRepository(GymDbContext context) : GenaricRepository<Session>(context), ISessionRepository
    {
        public IEnumerable<Session> GetAllSessionWithTrainerAndCategory()
        {
            return context.Sessions.Include(x => x.Trainer)
                 .Include(x => x.Category)
                 .ToList();
        }
      

        public int GetCountoFBookedSlots(int id)
        {

            return context.MemberSessions.Count(x => x.SessionId == id);
        }

        public Session GetWithTrainerAndCategory(int id)
        {
            return context.Sessions.Include(x => x.Trainer)
               .Include(x => x.Category)
               .FirstOrDefault(x => x.Id == id);
              
        }
    }
}
