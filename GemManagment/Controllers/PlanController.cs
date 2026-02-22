using GymManagment.BLL.Services.Interfaces;
using GymManagment.BLL.ViewModels.PlanViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagment.PL.Controllers
{
    [Authorize]
    public class PlanController(IPlanService planService) : Controller
    {
        public IActionResult Index()
        {
            var plans = planService.GetAll();           
            return View(plans);
        }
        public IActionResult Details(int id)
        {
            if (id <= 0) return RedirectToAction(nameof(Index));
            var plan=planService.Get(id);
            if(plan is null)
            {
                TempData["ErrorMessage"] = "Plan Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(plan);
        }
        public IActionResult Edit(int id)
        {
            if (id <= 0) return RedirectToAction(nameof(Index));
            var plan = planService.GetToUpdate(id);
            if(plan is null)
            {
                ViewData["FalidMessage"] = "Plan Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(plan);
        }
        [HttpPost]
        public IActionResult Edit([FromRoute]int id,UpdatePlanViewModel plan)
        {
            if (id <= 0) return RedirectToAction(nameof(Index));
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("WrongData", "Check the Your Data");
                return View(plan);
            }
            var flag=planService.Update(id,plan);
            if (!flag)
            {
                TempData["ErrorMessage"] = "Plan not Updated";
                return RedirectToAction(nameof(Index));
            }
            TempData["SuccessMessage"] = "Plan Updated Successfully";
            return RedirectToAction(nameof(Index));
        }
        public IActionResult ToggelStatus(int id)
        {
            if(id<=0)return RedirectToAction(nameof(Index));
           

            var flag = planService.ToggelStatus(id);
            if (!flag)
            {
                TempData["ErrorMessage"] = "Status Not Changes ,Check If Have Member In this Plan";
                return RedirectToAction("Index");
            }
            TempData["SuccessMessage"] = "Status Changes Successfully";
            return RedirectToAction(nameof(Index));

            
        }
    }
}
