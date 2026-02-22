using AutoMapper.Execution;
using GymManagment.BLL.Services.Interfaces;
using GymManagment.BLL.ViewModels.MembershipViewModels;
using GymManagment.DAL.Entites;
using GymManagment.DAL.Repositotys.Interfaces;
using Microsoft.AspNetCore.Routing.Matching;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagment.BLL.Services.Classes
{
    internal class MembershipService(IUnitOfWork unitOfWork,IMembershipRepository membershipRepository,IFinanceService financeService) : IMembershipService
    {
        
        public IEnumerable<MembershipViewModel> GetAll()
        {
            var memberships = membershipRepository.GetAll_Include_Plan_Member();

            var membershipViewModels = memberships.Where(ms=>DateTime.Now<ms.EndDate).Select(m => new MembershipViewModel
            {
                Id = m.Id,
                MemberName = m.Member.Name,
                PlanName = m.Plan.Name,
                StartDate = m.CreatedAt,
                EndDate = m.EndDate
            }).ToList();

            return membershipViewModels;


        }
        public bool Cancel(int id)
        {
           unitOfWork.GetRepository<Membership>().Delete(id);
           return unitOfWork.SaveChanges()>0;
        }

        public bool Create(CreateMembershipViewModel cm)
        {
            var plan= unitOfWork.GetRepository<Plan>().Get(cm.planId);
            if (plan is null) return false ;
            
            DateOnly today= DateOnly.FromDateTime(DateTime.Now);
            DateTime enddate=today.AddDays(plan.DurationDate).ToDateTime(TimeOnly.MinValue);
            var membership = new Membership
            {
                MemberId = cm.memberId,
                PlanId = cm.planId,
                CreatedAt = cm.startDate,
                EndDate = enddate
            };
            unitOfWork.GetRepository<Membership> ().Add(membership);
            bool flag= unitOfWork.SaveChanges()>0;
            financeService.AddFinanceRecord(membership);
            return flag;
        }

        public Membership Get(int id)
        {
           return unitOfWork.GetRepository<Membership>().Get(id);
        }
      
    }
}
