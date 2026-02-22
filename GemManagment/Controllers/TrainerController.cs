using GymManagment.BLL.Services.Interfaces;
using GymManagment.BLL.ViewModels.TrainerViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.ValueGeneration.Internal;

namespace GymManagment.PL.Controllers
{
    [Authorize(Roles ="SuperAdmain")]
    public class TrainerController(ITrainerSerice trainerSerice,ISessionService sessionService) : Controller
    {
        public IActionResult Index()
        {
            var trainers = trainerSerice.GetAll();
            return View(trainers);
        }
      
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(CreateTrainerViewModel t)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("Errors","Member not Created");
                return View(t);
            }
            var flag = trainerSerice.Create(t);
            if (!flag)
            {
                ModelState.AddModelError("Errors", "Ckeck Email and phone must be Uniqe Owend by one Trainer");
                return View(t);
            }
            TempData["SuccessMessage"] = "Trainer Created Successfuly";
            return RedirectToAction(nameof(Index));
         
        }

        public IActionResult Details(int id)
        {
            if (id <= 0)
            {
                return RedirectToAction(nameof(Index));
            }
            var trainer= trainerSerice.GetDetails(id);
            if(trainer is null)
            {
                TempData["FaildMessage"] = "Trainer Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);

        }

        public IActionResult Edit(int id)
        {
            if (id <= 0)
            {
                return RedirectToAction(nameof(Index));
            }
            var trainer=trainerSerice.GetToUpdate(id);
            if(trainer is null)
            {
                TempData["FaildMessage"] = "Trainer Not exist ";
                return RedirectToAction(nameof(Index));
            }
            return View (trainer);
        }
        [HttpPost]
        public IActionResult Edit(TrainerToUpdateViewModel t,[FromRoute]int id)
        {
            if (!ModelState.IsValid)
            {
                return View(t);
            }

            var trainer = trainerSerice.Get(id);
            if(trainer is  null)
            {
                return RedirectToAction("Index");
            }
            var flag = trainerSerice.Update(t, id);
            if (!flag)
            {
                TempData["FaildMessage"] = "Trainer not updated Try again";
                return RedirectToAction(nameof(Index));
            }
            TempData["SuccessMessage"] = "Trainer updated Successfuly";
            return RedirectToAction(nameof(Index));

        }

        public IActionResult Delete(int id)
        {
            if (id <= 0)
            {
                return RedirectToAction(nameof(Index));
            }
            var trainer = trainerSerice.Get(id);
            if(trainer is null)
            {
                return RedirectToAction(nameof(Index));
            }
            ViewBag.TrainerId = id;
            ViewBag.Name = trainer.Name;
            return View();
        }
        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            if(id<=0)return RedirectToAction(nameof(Index));
            var sessions = sessionService.GetAll();
            var trainer=trainerSerice.Get(id);
            if(trainer is null) return RedirectToAction(nameof(Index));

            var ishaveTrainer = sessions.FirstOrDefault(s => s.TrainerName == trainer.Name );
            if(ishaveTrainer is not null)
            {
                TempData["FaildMessage"] = $"Trainer {trainer.Name} have a UpComing Sessions Can not Delete It";
                return RedirectToAction(nameof(Index));
            }
            var flag = trainerSerice.Remove(id);
            if (!flag)
            {
                TempData["FaildMessage"] = "Trainer IS Not Found";
                

            }
            else
            {
                TempData["SuccessMessage"] = "Trainer Deleted";
            }
            return RedirectToAction(nameof(Index));

        }
    }
}
