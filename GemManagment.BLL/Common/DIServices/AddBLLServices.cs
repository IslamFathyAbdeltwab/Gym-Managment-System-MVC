using AutoMapper;
//using GymManagment.BLL.Services.Attachment;
using GymManagment.BLL.Services.Classes;
using GymManagment.BLL.Services.Interfaces;
using GymManagment.DAL.Repositotys.Classes;
using GymManagment.DAL.Repositotys.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagment.BLL.Common.DIServices
{
    public static  class AddBLLServices
    {
        public static void AddServicesBLL(this IServiceCollection sc)
        {
            sc.AddAutoMapper(x=>x.AddProfile(new mappingProfile()));
            sc.AddScoped<IAnalyticService,AnalyticService>();
            sc.AddScoped<IMemberService, MemberService>();
            sc.AddScoped<ITrainerSerice, TrainerService>();
            sc.AddScoped<IPlanService, PlanService>();
            sc.AddScoped<ISessionService, SessionService>();
            sc.AddScoped<IAttachmentService, AttachmentService>();
            sc.AddScoped<IAccountService, AccountService>();
            sc.AddScoped<IMembershipService, MembershipService>();
            sc.AddScoped<IMemberSessionService, MemberSessionService>();
            sc.AddScoped<IFinanceService, FinanceService>();


        }
    }
}
