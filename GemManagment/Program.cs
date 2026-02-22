using GymManagment.BLL.Common.DIServices;
using GymManagment.DAL.Common.Services;
using GymManagment.DAL.Data.Contexts;
using GymManagment.DAL.Data.DataSeed;
using GymManagment.DAL.Entites;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GemManagment
{
    public class Program
    {
        public static void Main(string[] args)
        {
            //args = new string[] { "--urls", "https://localhost:6000" };
            //var builder = WebApplication.CreateBuilder(args);
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            


            builder.Services.AddControllersWithViews();
            builder.Services.AddDALservices(builder.Configuration);
            builder.Services.AddServicesBLL();
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(config =>
            {
                config.User.RequireUniqueEmail = true;
            }).AddEntityFrameworkStores<GymDbContext>();
            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Account/Login";
                options.AccessDeniedPath = "/Account/AccessDenied";
            });

            #region Seeding -Migration

            var app = builder.Build();
            using var scope=app.Services.CreateScope();
            var dbcontext = scope.ServiceProvider.GetRequiredService<GymDbContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>(); ;

            var pendingMigration = dbcontext.Database.GetPendingMigrations();
            if(pendingMigration != null && pendingMigration.Any())
                dbcontext.Database.Migrate();
            SeedData.Seed(dbcontext);
            SeedData.IdentitySeed(userManager, roleManager);
            #endregion

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseStaticFiles();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Account}/{action=Login}/{id?}")
                .WithStaticAssets();

            //app.MapControllerRoute(
            //    name: "test",
            //    pattern: "iilsjdflkajsdf/{action}",
            //    defaults: new { controller = "Home", action = "Index" }

            //    );
            app.Run();
        }
    }
}
