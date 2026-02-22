using GymManagment.DAL.Data.Contexts;
using GymManagment.DAL.Entites;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace GymManagment.DAL.Data.DataSeed
{
    public static class SeedData
    {
        //in development
        public static bool Seed(GymDbContext context)
        {

            try
            {
                var plans = context.Plans.ToList();
                var categories = context.Categorys.ToList();
                if (plans.Any() && categories.Any()) return false;

                if (!plans.Any())
                {
                    var data = LoadDataFromJsonFile<Plan>("plans.json");
                    if (data.Any())
                    {
                        context.Plans.AddRange(data);

                    }
                }
                if (!categories.Any())
                {
                    var data = LoadDataFromJsonFile<Category>("categories.json");
                    if (data.Any())
                    {
                        context.Categorys.AddRange(data);
                    }
                }




                return context.SaveChanges() > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return false;
            }
        }
        static List<T> LoadDataFromJsonFile<T>(string fileName)
        {
            //D:\courses\back End\route\ASP.NET\mvc\aliaa tarek Mvc\GemManagment\GemManagment\wwwroot\Files\DataSeed\categories.json
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Files\\DataSeed", fileName);
            if (!File.Exists(filePath)) return [];
            string data = File.ReadAllText(filePath);
            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true,
            };
            return JsonSerializer.Deserialize<List<T>>(data, options) ?? new List<T>() { };
        }

        public static bool IdentitySeed(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {

            try
            {
                var hasusers = userManager.Users.Any();
                var hasroles = roleManager.Roles.Any();
                if (hasusers && hasroles) return false;
                if (!hasroles)
                {
                    var roles = new List<IdentityRole>()
                {
                    new(){Name="SuperAdmain"},
                    new(){Name="Admain"}
                };
                    foreach (var role in roles)
                    {
                        if (!roleManager.RoleExistsAsync(role.Name).Result)
                        {
                            roleManager.CreateAsync(role).Wait();
                        }
                    }
                }
                if (!hasusers)
                {
                    var MainAdmain = new ApplicationUser()
                    {
                        FirstName = "Islam",
                        LastName = "Fathy",
                        UserName = "IslamFathy",
                        Email = "islamfathy@gmail.com",
                        PhoneNumber = "01103917396"
                    };
                    userManager.CreateAsync(MainAdmain, "P@ssw0rd").Wait() ;
                    userManager.AddToRoleAsync(MainAdmain, "SuperAdmain").Wait();
                    var Admain = new ApplicationUser()
                    {
                        FirstName = "gemy",
                        LastName = "gamal",
                        UserName = "gemyGamal",
                        Email = "gemyGamal@gmail.com",
                        PhoneNumber = "01210114371",
                    };
                    userManager.CreateAsync(Admain, "P@ssw0rd").Wait();
                    userManager.AddToRoleAsync(Admain, "Admain").Wait();

                }
                return true;

            }
            catch (Exception ex)
            {
                Console.WriteLine("seeding auth have issue", ex);
                return false;
            }

        }


    }
}

