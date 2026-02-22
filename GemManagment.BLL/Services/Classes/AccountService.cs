using GymManagment.BLL.Services.Interfaces;
using GymManagment.BLL.ViewModels.AccountViewModels;
using GymManagment.DAL.Entites;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagment.BLL.Services.Classes
{
    public class AccountService(UserManager<ApplicationUser> userManager) : IAccountService
    {
        private readonly UserManager<ApplicationUser> userManager = userManager;

        public ApplicationUser? ValidateUser(LoginViewModel loginViewModel)
        {
            var user=userManager.FindByEmailAsync(loginViewModel.Email).Result;
            if (user == null) return null;
            var isPasswordValid = userManager.CheckPasswordAsync(user, loginViewModel.Password).Result;
            return isPasswordValid ? user : null;
        }
    }
}
