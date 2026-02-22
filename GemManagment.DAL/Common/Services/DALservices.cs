using GymManagment.DAL.Data.Contexts;
using GymManagment.DAL.Entites;
using GymManagment.DAL.Repositotys.Classes;
using GymManagment.DAL.Repositotys.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagment.DAL.Common.Services
{
    public static  class DALservices
    {
        public static void AddDALservices(this IServiceCollection sc,IConfigurationManager con)
        {
            sc.AddDbContext<GymDbContext>(options =>
            {
                options.UseSqlServer(con.GetSection("ConnectionStrings")["GymConnection"]); 
            });
            sc.AddScoped<IPlanRepository, PlanRepository>();
            sc.AddScoped<IUnitOfWork, UnitOfWork>();
            sc.AddScoped<ISessionRepository, SessionRepository>();
            sc.AddScoped<IMembershipRepository, MembershipRepository>();
            sc.AddScoped<ImemberSessionRepository,MemberSessionRepository>();


        }
    }
}
