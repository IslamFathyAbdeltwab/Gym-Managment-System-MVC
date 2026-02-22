using GymManagment.BLL.Services.Interfaces;
using GymManagment.BLL.ViewModels.AccountViewModels;
using GymManagment.DAL.Entites;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;

namespace GymManagment.PL.Controllers
{
    public class AccountController(IAccountService accountService,SignInManager<ApplicationUser> signInManager) : Controller
    {
        private readonly IAccountService accountService = accountService;
        //login
       public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)return View(model);
            var user = accountService.ValidateUser(model);
            if(user is null)
            {
                ModelState.AddModelError("InvalidLogin", "Invalid Email or Password.");
                return View(model);
            }
            var result= signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, lockoutOnFailure: false).Result;
            if (result.IsNotAllowed)
                ModelState.AddModelError("InvalidLogin", "Yout Account is Not Allowed");
            if(result.IsLockedOut)
                ModelState.AddModelError("InvalidLogin", "Yout Account is Locked Out");
            if (result.Succeeded)
                return RedirectToAction(nameof(Index), "Home");
            return View(model);


        }
        
        //logout
        public IActionResult LogOut()
        {
            signInManager.SignOutAsync().GetAwaiter().GetResult();
            return View(nameof(Login));
        }
        //access denied
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
