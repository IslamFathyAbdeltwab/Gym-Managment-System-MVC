using GymManagment.BLL.Services.Interfaces;
using GymManagment.BLL.ViewModels.PlanViewModels;
using GymManagment.DAL.Entites;
using GymManagment.DAL.Repositotys.Classes;
using GymManagment.DAL.Repositotys.Interfaces;
using Microsoft.Extensions.Logging.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagment.BLL.Services.Classes
{
    public class PlanService(IUnitOfWork unitOfWork) : IPlanService
    {
        public PlanViewModel Get(int id)
        {

            var plan = unitOfWork.GetRepository<Plan>().Get(id);
            return new PlanViewModel
            {
                Id = plan.Id,
                Name = plan.Name,
                Description = plan.Description,
                IsActive = plan.IsActive,
                Price = plan.Price,
                DurationDays = plan.DurationDate,

            };

        }

        public IEnumerable<PlanViewModel> GetAll()
        {
            var plans = unitOfWork.GetRepository<Plan>().GetAll();
            if (plans is null || !plans.Any()) return null;
            return plans.Select(plan => new PlanViewModel
            {
                Id = plan.Id,
                Name = plan.Name,
                Description = plan.Description,
                IsActive = plan.IsActive,
                Price = plan.Price,
                DurationDays = plan.DurationDate,
            });

        }

        public UpdatePlanViewModel GetToUpdate(int id)
        {
            var plan = unitOfWork.GetRepository<Plan>().Get(id);
            if (plan is null || plan.IsActive != false || IsHaveActiveMembers(id)) return null;
            return new UpdatePlanViewModel
            {
                Name = plan.Name,
                Description = plan.Description,
                Price = plan.Price,
                DurationDays = plan.DurationDate,

            };
        }

        public bool ToggelStatus(int id)
        {
            var plan = unitOfWork.GetRepository<Plan>().Get(id);
            if (plan is null || IsHaveActiveMembers(id)) return false;

            plan.IsActive = plan.IsActive == true ? false : true;
            plan.UpdatedAt = DateTime.Now;
            try
            {

            unitOfWork.GetRepository<Plan>().Update(plan);
            return unitOfWork.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }


        }

        public bool Update(int id, UpdatePlanViewModel updatePlan)
        {
            var plan = unitOfWork.GetRepository<Plan>().Get(id);
            if (plan is null || IsHaveActiveMembers(id)) return false;
            try
            {
                (plan.Price, plan.Description, plan.DurationDate, plan.UpdatedAt) =
                (updatePlan.Price, updatePlan.Description, updatePlan.DurationDays, DateTime.Now);
                unitOfWork.GetRepository<Plan>().Update(plan);
                return unitOfWork.SaveChanges() > 0;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        #region HelperMethods

        bool IsHaveActiveMembers(int id)
        {
            var members = unitOfWork.GetRepository<Membership>().GetAll(ms => ms.PlanId == id && ms.Status == "Active");
            return members.Any();
        }
        #endregion
    }
}
