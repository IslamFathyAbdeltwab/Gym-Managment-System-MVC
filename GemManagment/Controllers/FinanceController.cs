using GymManagment.BLL.Services.Interfaces;
using GymManagment.BLL.ViewModels.Finance;
using Microsoft.AspNetCore.Mvc;

namespace GymManagment.PL.Controllers
{
    public class FinanceController : Controller
    {

        private readonly IFinanceService _financeService;

        public FinanceController(IFinanceService financeService)
        {
            _financeService = financeService;
        }

        // 🔹 Dashboard view
        public IActionResult Index()
        {
            // Total income
            var totalIncome = _financeService.GetTotalIncome();

            // Current month & year
            var currentMonth = DateTime.Now.Month;
            var currentYear = DateTime.Now.Year;

            var monthlyIncome = _financeService.GetMonthlyIncome(currentMonth, currentYear);
            var yearlyIncome = _financeService.GetYearlyIncome(currentYear);

            // Monthly new members
            var monthlyNewMembers = _financeService.GetMonthlyNewMembers(currentYear);

            // Revenue by plan
            var revenueByPlan = _financeService.GetRevenueByPlan();

            // Prepare view model
            var model = new FinanceDashboardViewModel
            {
                TotalIncome = totalIncome,
                MonthlyIncome = monthlyIncome,
                YearlyIncome = yearlyIncome,
                MonthlyNewMembers = monthlyNewMembers,
                RevenueByPlan = revenueByPlan
            };

            return View(model);
        }
    }
}

