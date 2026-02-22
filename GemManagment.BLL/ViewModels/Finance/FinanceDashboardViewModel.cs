using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagment.BLL.ViewModels.Finance
{
    public class FinanceDashboardViewModel
    {
        public decimal TotalIncome { get; set; }
        public decimal MonthlyIncome { get; set; }
        public decimal YearlyIncome { get; set; }

        // Month -> New members count
        public Dictionary<int, int> MonthlyNewMembers { get; set; }

        // Plan Name -> Revenue
        public Dictionary<string, decimal> RevenueByPlan { get; set; }
    }
}
