using GymManagment.BLL.Services.Interfaces;
using GymManagment.BLL.ViewModels.AnalyticsViewModels;
using GymManagment.DAL.Entites;
using GymManagment.DAL.Repositotys.Interfaces;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagment.BLL.Services.Classes
{
    public class AnalyticService(IUnitOfWork unitOfWork) : IAnalyticService
    {
        public AnalyticsViewModel Get()
        {
            var sessions = unitOfWork.GetRepository<Session>();
            var ActiveMembers = unitOfWork.GetRepository<Membership>().GetAll(ms => ms.Status == "Active");


            return new AnalyticsViewModel
            {
                TotalTrainers = unitOfWork.GetRepository<Trainer>().GetAll().Count(),
                TotalMember = unitOfWork.GetRepository<Member>().GetAll().Count(),
                ActiveMembers = unitOfWork.GetRepository<Membership>().GetAll(ms => ms.Status == "Active").Count(),

                UpcomingSessions = sessions.GetAll(s => s.StartDate > DateTime.Now).Count(),
                OngoingSessions = sessions.GetAll(s => s.StartDate <= DateTime.Now && s.EndDate > DateTime.Now).Count(),
                CompletedSessions = sessions.GetAll(s => s.EndDate < DateTime.Now).Count()
            };
        }
    }
}
