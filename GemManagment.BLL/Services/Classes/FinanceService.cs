using GymManagment.BLL.Services.Interfaces;
using GymManagment.DAL.Entites;
using GymManagment.DAL.Repositotys.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagment.BLL.Services.Classes
{
    public class FinanceService(IUnitOfWork unitOfWork,IMembershipRepository membershipRepository) : IFinanceService
    {
        

        // 🔹 Add finance record when membership added
        public void AddFinanceRecord(Membership membership)
        {
            var finance = new Finance
            {
                MembershipId = membership.Id,
                Amount = membership.Plan.Price,
                DateReceived = membership.CreatedAt,
                Month = membership.CreatedAt.Month,
                Year = membership.CreatedAt.Year
            };

            unitOfWork.GetRepository<Finance>().Add(finance);
            unitOfWork.SaveChanges();
        }

        // 🔹 Total income
        public decimal GetTotalIncome()
        {
            
            var records = unitOfWork.GetRepository<Finance>().GetAll();
            return records.Sum(f => f.Amount);
        }

        // 🔹 Monthly income
        public decimal GetMonthlyIncome(int month, int year)
        {
            var records = unitOfWork.GetRepository<Finance>().GetAll();
            return records
                .Where(f => f.Month == month && f.Year == year)
                .Sum(f => f.Amount);
        }

        // 🔹 Yearly income
        public decimal GetYearlyIncome(int year)
        {
            var records = unitOfWork.GetRepository<Finance>().GetAll();
            return records
                .Where(f => f.Year == year)
                .Sum(f => f.Amount);
        }

        // 🔹 Monthly new members count
        public Dictionary<int, int> GetMonthlyNewMembers(int year)
        {
            var finances = unitOfWork.GetRepository<Finance>().GetAll();
            return finances
                .Where(f => f.Year == year)
                .GroupBy(f => f.Month)
                .ToDictionary(g => g.Key, g => g.Count());
        }

        // 🔹 Revenue by plan
        public Dictionary<string, decimal> GetRevenueByPlan()
        {
            var records = unitOfWork.GetRepository<Finance>().GetAll();
            var memberships = membershipRepository.GetAll_Include_Plan_Member();

            return records
                .Join(
                    memberships,
                    f => f.MembershipId,
                    m => m.Id,
                    (f, m) => new { Finance = f, PlanName = m.Plan.Name }
                )
                .GroupBy(x => x.PlanName)
                .ToDictionary(
                    g => g.Key,
                    g => g.Sum(x => x.Finance.Amount)
                );
        }


    }

}

