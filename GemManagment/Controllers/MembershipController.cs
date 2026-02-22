using GymManagment.BLL.Services.Classes;
using GymManagment.BLL.Services.Interfaces;
using GymManagment.BLL.ViewModels.MembershipViewModels;
using GymManagment.DAL.Entites;
using Microsoft.AspNetCore.Mvc;

namespace GymManagment.PL.Controllers
{
    public class    MembershipController(IMembershipService membershipService,IPlanService planService,IMemberService memberService,IFinanceService financeService) : Controller
    {
        public IActionResult Index(string? search, int page = 1)
        {
            int pageSize = 5;

            var query = membershipService
                .GetAll()
                .OrderBy(m => m.MemberName)
                .AsQueryable();

            // 🔎 Server-side search (database level)
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(m =>
                    m.MemberName.Contains(search) ||
                    m.PlanName.Contains(search));
            }

            int totalRecords = query.Count();
            int totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

            var memberships = query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.Search = search;

            return View(memberships);
        }
        public IActionResult Create()
        {
            var plans=planService.GetAll();
            var members=memberService.GetAll();

            ViewBag.plans=plans;
            ViewBag.members=members;
            return View(); 
        }
        [HttpPost]
        public IActionResult Create(CreateMembershipViewModel cm)
        {
            if(!ModelState.IsValid)
            {
               ModelState.AddModelError("Invalid", "Must choise a member and plan");
                return View(cm);
            }
            var member= membershipService.Get(cm.memberId);

            
            var flag =membershipService.Create(cm);

            if (!flag)
            {
                TempData["Error"] = "Failed to create membership.";
            }
            else
            {
                TempData["Success"] = "Membership created successfully.";
            }

                return RedirectToAction(nameof(Index));
        }

        public IActionResult CancelModel(int id)
        {
            if (id <= 0) return RedirectToAction(nameof(Index));
            //var member = membershipService.Get(id);
            //if (member is null) return RedirectToAction(nameof(Index));
            TempData["id"] = id;
            return View();
        }

        [HttpPost]
        public IActionResult Cancel([FromRoute]int id)
        {
            if(id<=0) return RedirectToAction(nameof(Index));
            var membership=membershipService.Get(id);
            if(membership==null)return RedirectToAction(nameof(Index));
            var flag=membershipService.Cancel(id);
            if (!flag)
            {
                TempData["Error"] = "Failed to cancel membership.";
            }
            else
            {
                TempData["Success"] = "Membership canceled successfully.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
