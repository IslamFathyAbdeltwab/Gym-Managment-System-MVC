
using GymManagment.BLL.Services.Interfaces;
using GymManagment.DAL.Entites;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace GemManagment.Controllers
{
    [Authorize]
    public class HomeController(IAnalyticService analyticService) : Controller
    {
        public IActionResult Index()
        {
            var data = analyticService.Get();
            return View(data); 
        }
        public JsonResult Trainers()
        {
            var trainer = new Trainer
            {
                Name = "islma",
                Phone = "01103917396"
            };
            return Json(trainer);
        }
        public FileResult Download()
        {
            var filepath = Path.Combine(Directory.GetCurrentDirectory(),"wwwroot\\Files\\Images\\Islam");
            var filebytes = System.IO.File.ReadAllBytes(filepath);
            return File(filebytes, "Text/Css", "islam");
        }

       
    }
}
