using GymManagment.BLL.Services.Interfaces;
using GymManagment.BLL.ViewModels.SessionViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagment.PL.Controllers
{
    [Authorize]
    public class SessionController(ISessionService sessionService): Controller
    {
        public IActionResult Index()
        {
            var sessions = sessionService.GetAll().OrderByDescending(s=>s.Status);
            return View(sessions);
        }
        public IActionResult Details(int id)
        {
            if (id <= 0) return RedirectToAction(nameof(Index));
            var session = sessionService.Get(id);
            if(session is null)
            {
                TempData["FaildMessage"] = "Session Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(session);

        }
        public IActionResult Create()
        {
            var categories = sessionService.GetCategoryDropDown();
            var trainers = sessionService.GetTrainerDropDown();

            ViewBag.Categories = categories;
            ViewBag.Trainers = trainers;
            return View();
        }
        [HttpPost]
        public IActionResult Create(CreateSessionViewModel session)
        {
            if (!ModelState.IsValid)
            {
                TempData["FaildMessage"] = "Session Not Created";
                return RedirectToAction(nameof(Index));
            }
            var flag = sessionService.Create(session);
            if (!flag)
            {
                ViewData["ErrorMessage"] = "Session Not Create ,Start Date Must be In future ,End Date Must be after Start Date";
                var categories = sessionService.GetCategoryDropDown();
                var trainers = sessionService.GetTrainerDropDown();

                ViewBag.Categories = categories;
                ViewBag.Trainers = trainers;
                return View(session);
            }
            else
            {
                TempData["SuccessMessage"] = "Session Created Successfully";
            }

            return RedirectToAction(nameof(Index));
        }
        public IActionResult Edit(int id)
        {
            if (id <= 0)return RedirectToAction(nameof(Index));
            var trainers= sessionService.GetTrainerDropDown();
            ViewBag.Trainers=trainers;
            var session=sessionService.GetToUpdate(id);
            return View(session);
        }
        [HttpPost]
        public IActionResult Edit([FromRoute]int id,UpdateSessionViewModel updatedSession)
        {
            if(id<=0)return RedirectToAction(nameof(Index));
            if(!ModelState.IsValid)
            {
                ModelState.AddModelError("Errors", "Model Not Updated . Check Your Data");

                return View(updatedSession);
            }
            var flag=sessionService.Update(id,updatedSession);
            if (!flag)
            {
                TempData["FaildMessage"] = "Session Not Updated ";
            }
            else
            {
                TempData["SuccessMessage"] = "Session  Updated Successfully";

            }
            return RedirectToAction(nameof(Index));

        }
        public IActionResult Delete(int id)
        {
            if (id <= 0) return RedirectToAction(nameof(Index));
            var session= sessionService.Get(id);
            ViewBag.SessionId = id;
            if (session == null) return RedirectToAction(nameof(Index));
            return View();
        }
        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            if (id <= 0) return RedirectToAction(nameof(Index));
            var session = sessionService.Get(id);
            if(session is null) return RedirectToAction(nameof(Index));
            var flag =sessionService.Remove(id);
            if (!flag)
            {
                TempData["FaildMessage"] = "Session Not Deleted T";
                return RedirectToAction(nameof(Index));

            }
            TempData["SuccessMessage"] = "Session Deleted Successfully";
            return RedirectToAction(nameof(Index));

        }
    }
}
