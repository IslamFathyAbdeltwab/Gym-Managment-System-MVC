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
    internal class MemberSessionRepository(GymDbContext context) : GenaricRepository<MemberSession>(context), ImemberSessionRepository
    {
        private readonly GymDbContext context = context;

        public bool Delete(int sessionId, int memberId)
        {
            var member=Get(memberId, sessionId);
            context.Remove(member);
            return context.SaveChanges() > 0;
        }

        public MemberSession Get(int memberId, int sessionId)
        {
            var membersession = context.MemberSessions.Where(ms => ms.MemberId == memberId && ms.SessionId == sessionId).FirstOrDefault();
            return membersession;
        }

        public IEnumerable<MemberSession> GetMemberSessionsIncludeMembers(int sessionId)
        {
            return context.MemberSessions.Where(MS => MS.SessionId == sessionId).Include(ms => ms.Member).ToList();
        }
    }
}
