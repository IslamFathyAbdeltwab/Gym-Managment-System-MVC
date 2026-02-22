using GymManagment.BLL.ViewModels.SessionViewModel;
using GymManagment.BLL.ViewModels.TrainerViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagment.BLL.Services.Interfaces
{
    public interface ISessionService
    {
        IEnumerable<SessionViewModel> GetAll();
        SessionViewModel Get(int id);
        bool Create(CreateSessionViewModel cs);
        bool Update(int id,UpdateSessionViewModel cs);
        UpdateSessionViewModel GetToUpdate(int id);
        bool Remove(int id);

       IEnumerable< CategorySelectViewModel> GetCategoryDropDown();
       IEnumerable< TrainerSelectViewModel >GetTrainerDropDown();

    }
}
