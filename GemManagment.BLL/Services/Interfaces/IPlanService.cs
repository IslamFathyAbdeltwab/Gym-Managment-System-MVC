using GymManagment.BLL.ViewModels.PlanViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagment.BLL.Services.Interfaces
{
    public interface IPlanService
    {
        IEnumerable<PlanViewModel> GetAll();
        PlanViewModel Get(int id);

        UpdatePlanViewModel GetToUpdate(int id);
        bool Update(int id, UpdatePlanViewModel plan);
        bool ToggelStatus(int planId);

    }
}
