using GymManagment.BLL.Services.Interfaces;
using GymManagment.BLL.ViewModels.MemberViewModels;
using GymManagment.DAL.Repositotys.Classes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.EntityFrameworkCore.ValueGeneration.Internal;

namespace GymManagment.PL.Controllers
{
    [Authorize(Roles = "SuperAdmain")]
    public class MemberController(IMemberService memberService,IMembershipService membershipService) : Controller
    {
        public ActionResult Index(string? search, int page = 1)
        {
            int pageSize = 5;

            var query = memberService.GetAll().AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.ToLower();
                query = query.Where(m =>
                    m.Name.ToLower().Contains(search) ||
                    m.Email.ToLower().Contains(search) ||
                    m.Phone.ToLower().Contains(search));
            }

            int totalItems = query.Count();

            var members = query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalItems / pageSize);
            ViewBag.Search = search;

            return View(members);
        }


        public ActionResult Details(int id)
        {
            if (id <= 0) return RedirectToAction(nameof(Index));
            var member = memberService.GetMemberDetails(id);
            if (member is null) return RedirectToAction(nameof(Index));
            return View(member);
        }

        public ActionResult HealthRecordDetails(int id)
        {
            if (id <= 0) return RedirectToAction(nameof(Index));
            var healthrecord = memberService.GetHealthRecord(id);
            if (healthrecord is null) return RedirectToAction(nameof(Index));
            return View(healthrecord);
        }

        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult CreateMember(CreateMemberViewModel createdmember)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("DataInvalid", "Check Data and Missing Feilds ,Check Health Record Feilds");

                return View(nameof(Create), createdmember);
            }
            bool result = memberService.Create(createdmember);
            if (result)
            {
                TempData["SuccessMessage"] = "Member Created Successfuly";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["ErrorMessage"] = "Member Failed To Create,Check Phone and Email must be uniqe unUsed Before with other Member";
                return View(nameof(Create),createdmember);
            }


        }

        public ActionResult Edit(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Id can not be Zero Or negative";
                return RedirectToAction(nameof(Index));
            }
            var member = memberService.GetMemberToUpdate(id);
            if (member is null)
            {
                TempData["ErrorMessage"] = "Member not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        [HttpPost]
        public ActionResult Edit([FromRoute] int id, MemberToUpdateViewModel updatemember)
        {
            if (!ModelState.IsValid) return View(updatemember);
            var res = memberService.UpdateMember(id, updatemember);
            if (res)
            {
                TempData["SucessMessage"] = "Member Updated Sucessfuly";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ViewData["ErrorMessage"] = "Check Phone,Email Must be unUsed before with Other Member";
            }
            return View(updatemember);
        }

        public ActionResult Delete(int id)
        {
            if (id <= 0)
            {
                return RedirectToAction(nameof(Index));
            }
            var member = memberService.GetMemberDetails(id);
            var flag = membershipService.GetAll().FirstOrDefault(ms=>ms.MemberName==member.Name);
            if(flag is not null)
            {
                TempData["ErrorMessage"] = $"Member {member.Name} Has active MemberShip .Can not Delete this member";
                return RedirectToAction(nameof(Index));
            }

            if (member is null)
            {
                TempData["ErrorMessage"] = "Member Not Fount";
                return RedirectToAction(nameof(Index));
            }
           
            ViewBag.MemberId = id;
            ViewBag.MemberName = member.Name;
            return View();
        }
        [HttpPost]
        public ActionResult DeleteConfirmed([FromForm] int id)
        {
            if (id <= 0)
            {
                return RedirectToAction(nameof(Index));
            }
            var member = memberService.GetMemberDetails(id);
            if (member is null)
            {
                TempData["ErrorMessage"] = "Member Not Fount";
                return RedirectToAction(nameof(Index));
            }
            

            var flag = memberService.RemoveMember(id);
            
            if (flag)
            {
                TempData["SuccessMessage"] = "member Deleted";
            }
            else
            {
                TempData["ErrorMessage"] = "Member Not Deleted ";
            }
            return RedirectToAction(nameof(Index));

        }
    }

}
