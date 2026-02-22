using GymManagment.BLL.Services.Interfaces;
using GymManagment.BLL.ViewModels.MemberViewModels;
using GymManagment.BLL.ViewModels.TrainerViewModels;
using GymManagment.DAL.Entites;
using GymManagment.DAL.Entites.Enums;
using GymManagment.DAL.Repositotys.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagment.BLL.Services.Classes
{
    public class TrainerService(IUnitOfWork unitOfWork) : ITrainerSerice
    {
        public IEnumerable<TrainerViewModel> GetAll()
        {
            var trainers = unitOfWork.GetRepository<Trainer>().GetAll();
            if (trainers is null || !trainers.Any()) return [];
            return trainers.Select(x => new TrainerViewModel
            {
                Id = x.Id,
                Name = x.Name,
                Eamil = x.Email,
                Phone = x.Phone,
                Specialization = x.Specialties.ToString()

            });
        }
        public TrainerViewModel Get(int id)
        {
            var trainer = unitOfWork.GetRepository<Trainer>().Get(id);
            if (trainer is null) return null;
            return new TrainerViewModel
            {
                Id = trainer.Id,
                Name = trainer.Name,
                Eamil = trainer.Email,
                Phone = trainer.Phone,
                Specialization = trainer.Specialties.ToString()
            };
        }
        public bool Create(CreateTrainerViewModel cm)
        {
            if (IsPhoneExist(cm.Phone) || IsEmailExist(cm.Email)) return false; //must tell the controller why return false ; becouse if need to distplay any msg
            var trainer = new Trainer
            {
                Name = cm.Name,
                Email = cm.Email,
                Phone = cm.Phone,
                Specialties = cm.specialization,
                Gender = cm.Gender,
                DateOfBirth = cm.DateOfBirth,
                Address = new Address
                {
                    BulidingNumber = cm.BuildingNumber,
                    City = cm.City,
                    Street = cm.Street,
                }



            };
            unitOfWork.GetRepository<Trainer>().Add(trainer);

            return unitOfWork.SaveChanges() > 0;
        }

        public TrainerDetailsViewModel GetDetails(int id)
        {
            var trainer = unitOfWork.GetRepository<Trainer>().Get(id);
            if (trainer is null) return null;
            return new TrainerDetailsViewModel
            {
                Name = trainer.Name,
                Email = trainer.Email,
                Phone = trainer.Phone,
                Specialization = trainer.Specialties.ToString(),
                DateOfBirth = trainer.DateOfBirth.ToString(),
                Address = $"{trainer.Address.BulidingNumber}-{trainer.Address.Street}-{trainer.Address.City}"

            };
        }

        public TrainerToUpdateViewModel GetToUpdate(int id)
        {
            var trainer = unitOfWork.GetRepository<Trainer>().Get(id);
            if (trainer is null) return null;
            return new TrainerToUpdateViewModel
            {
                Name = trainer.Name,
                Email = trainer.Email,
                Phone = trainer.Phone,
                Street = trainer.Address.Street,
                City = trainer.Address.City,
                BulidingNumber = trainer.Address.BulidingNumber,
                Specialties = trainer.Specialties
            };
        }
        public bool Update(TrainerToUpdateViewModel t, int id)
        {
            var trainer = unitOfWork.GetRepository<Trainer>().Get(id);
            if (trainer is null || IsEmailExist(t.Email,id) || IsPhoneExist(t.Phone,id)) return false;   // way check the email and phone so can not update the traier exept change the email and phone 

            (trainer.Email, trainer.Phone, trainer.Specialties, trainer.Address.City, trainer.Address.BulidingNumber, trainer.Address.Street, trainer.UpdatedAt) =
                (t.Email, t.Phone, t.Specialties, t.City, t.BulidingNumber, t.Street, DateTime.Now);
            unitOfWork.GetRepository<Trainer>().Update(trainer);
            return unitOfWork.SaveChanges() > 0;
        }

        public bool Remove(int id)
        {
            var trainer = unitOfWork.GetRepository<Trainer>().Get(id);
            if (trainer is null ||HaveActiveSessions(id)) return false;
            unitOfWork.GetRepository<Trainer>().Delete(id);
            return unitOfWork.SaveChanges()>0;
        }


        #region Helper
        bool IsEmailExist(string email ,int id=-1)
        {
            bool flag = unitOfWork.GetRepository<Trainer>().GetAll(t => t.Email == email&& t.Id !=id).Any();
            return flag;
        }
        bool IsPhoneExist(string phone,int id=-1)
        {
            bool flag = unitOfWork.GetRepository<Trainer>().GetAll(t => t.Phone == phone && t.Id !=id).Any();
            return flag;
        }
        bool HaveActiveSessions(int id)
        {
            var flag = unitOfWork.GetRepository<Session>().GetAll(s => s.TrainerId == id && s.StartDate > DateTime.Now).Any();

            return flag;
        }

    }
        #endregion

}

