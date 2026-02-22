using AutoMapper;
using GymManagment.BLL.Services.Interfaces;
using GymManagment.BLL.ViewModels.SessionViewModel;
using GymManagment.BLL.ViewModels.TrainerViewModels;
using GymManagment.DAL.Data.Contexts;
using GymManagment.DAL.Entites;
using GymManagment.DAL.Repositotys.Classes;
using GymManagment.DAL.Repositotys.Interfaces;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace GymManagment.BLL.Services.Classes
{
    public class SessionService(IUnitOfWork unitOfWork, IMapper mapper) : ISessionService
    {
        public IEnumerable<SessionViewModel> GetAll()
        {
            var sessions = unitOfWork.SessionRepository.GetAllSessionWithTrainerAndCategory();
            if (!sessions.Any()) return [];
            //return sessions.Select(s => new SessionViewModel
            //{
            //    Id = s.Id,
            //    Description = s.Description,
            //    StartDate = s.StartDate,
            //    EndDate = s.EndDate,
            //    Capacity = s.Capacity,
            //    TrainerName = s.Trainer.Name,
            //    CategoryName = s.Trainer.Name,
            //    AvailableSlots = s.Capacity - unitOfWork.SessionRepository.GetCountoFBookedSlots(s.Id)

            //});
            var mappedSesson = mapper.Map<IEnumerable<Session>, IEnumerable<SessionViewModel>>(sessions);
            foreach (var s in mappedSesson)
            {
                s.AvailableSlots = s.Capacity - unitOfWork.SessionRepository.GetCountoFBookedSlots(s.Id);
            }
            return mappedSesson;

        }
        public SessionViewModel Get(int id)
        {
            var s = unitOfWork.SessionRepository.GetWithTrainerAndCategory(id);

            if (s is null) return null;
            var mappedSession = mapper.Map<Session, SessionViewModel>(s);
            mappedSession.AvailableSlots = mappedSession.Capacity - unitOfWork.SessionRepository.GetCountoFBookedSlots(id);
            return mappedSession;
        }

        public bool Create(CreateSessionViewModel cs)
        {
            try
            {
                if (!IsTrainerExist(cs.TrainerId) || !IsCategoryExist(cs.CategoryId) || !IsTimeValid(cs.StartDate, cs.EndDate)) return false;
                if (cs.CategoryId > 25 || cs.Capacity < 0) return false;
                Session session = mapper.Map<Session>(cs);
                unitOfWork.SessionRepository.Add(session);

                return unitOfWork.SaveChanges() > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return false;
            }
        }

        public UpdateSessionViewModel GetToUpdate(int id)
        {
            var session = unitOfWork.SessionRepository.Get(id);
            //if (!IsAvaliableForUpdate(session)) return null;
            return mapper.Map<UpdateSessionViewModel>(session);


        }
        public bool Update(int id, UpdateSessionViewModel Usession)
        {
            try
            {
                var session = unitOfWork.SessionRepository.Get(id);
                //if (!IsAvaliableForUpdate(session)) return false;
                if (!IsTrainerExist(session.TrainerId)) return false;
                if (!IsCategoryExist(session.CategoryId)) return false;
                if (!IsTimeValid(session.StartDate, session.EndDate)) return false;

                mapper.Map(Usession, session);
                session.UpdatedAt = DateTime.Now;
                unitOfWork.SessionRepository.Update(session);
                return unitOfWork.SaveChanges() > 0;
            }
            catch
            {

                return false;
            }
        }
        public bool Remove(int id)
        {
            try
            {
                var session = unitOfWork.SessionRepository.Get(id);
                if (!IsAvaliableForDelete(session)) return false;
                unitOfWork.SessionRepository.Delete(id);
                return unitOfWork.SaveChanges() > 0;

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return false;

            }

        }

        public IEnumerable< CategorySelectViewModel> GetCategoryDropDown()
        {
            var categorys = unitOfWork.GetRepository<Category>().GetAll();
            var cats = mapper.Map<IEnumerable<CategorySelectViewModel>>(categorys);//must add map
            return cats;
        }

        public IEnumerable< TrainerSelectViewModel> GetTrainerDropDown()
        {
            var trainers=unitOfWork.GetRepository<Trainer>().GetAll();
            var trs=mapper.Map<IEnumerable<TrainerSelectViewModel>>(trainers);
            return trs;
        }

        #region Helper

        bool IsAvaliableForDelete(Session s)
        {
            if (s is null) return false;
            if (s.StartDate <= DateTime.Now && s.EndDate > DateTime.Now) return false;
            if (s.StartDate > DateTime.Now) return false;
            var hasactiveBooking = unitOfWork.SessionRepository.GetCountoFBookedSlots(s.Id) > 0;
            if (hasactiveBooking) return false;
            return true;



        }
        bool IsAvaliableForUpdate(Session s)
        {
            if (s is null) return false;
            if (s.StartDate <= DateTime.Now) return false;
            if (s.EndDate <= DateTime.Now) return false;
            var hasactiveBooking = unitOfWork.SessionRepository.GetCountoFBookedSlots(s.Id) > 0;
            if (hasactiveBooking) return false;
            return true;



        }
        bool IsTrainerExist(int id)
        {
            return unitOfWork.GetRepository<Trainer>().Get(id) is not null;

        }

        bool IsCategoryExist(int id)
        {
            return unitOfWork.GetRepository<Category>().Get(id) is not null;
        }

        bool IsTimeValid(DateTime startDate, DateTime enddate)
        {
            return enddate > startDate && startDate >= DateTime.Now;
        }

      
        #endregion
    }

}
