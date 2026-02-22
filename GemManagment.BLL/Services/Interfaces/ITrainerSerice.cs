using GymManagment.BLL.ViewModels.TrainerViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagment.BLL.Services.Interfaces
{
    public interface ITrainerSerice
    {
        IEnumerable<TrainerViewModel> GetAll();
        TrainerViewModel Get(int id);
        bool Create(CreateTrainerViewModel cm);
        TrainerDetailsViewModel GetDetails(int id);
        TrainerToUpdateViewModel GetToUpdate(int id);
        bool Update(TrainerToUpdateViewModel t, int id);
        bool Remove(int id);



    }
}
