using GymManagment.DAL.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagment.BLL.Services.Interfaces
{
    public interface IFinanceService
    {
        void AddFinanceRecord(Membership membership);
        decimal GetTotalIncome();
        decimal GetMonthlyIncome(int month, int year);
        decimal GetYearlyIncome(int year);
        Dictionary<int, int> GetMonthlyNewMembers(int year);
        Dictionary<string, decimal> GetRevenueByPlan();
    }
}

