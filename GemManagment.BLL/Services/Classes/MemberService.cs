
using GymManagment.BLL.Services.Interfaces;
using GymManagment.BLL.ViewModels.MemberViewModels;
using GymManagment.DAL.Entites;
using GymManagment.DAL.Repositotys.Classes;
using GymManagment.DAL.Repositotys.Interfaces;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagment.BLL.Services.Classes
{
    public class MemberService(IUnitOfWork unitOfWork,IAttachmentService attachmentService
    
       ) : IMemberService
    {
     
        public IEnumerable<MemberViewModel> GetAll()
        {
            int count=unitOfWork.GetRepository<Member>().Count;
           
            

            var res = unitOfWork.GetRepository<Member>().GetAll();
            if (res == null || !res.Any()) return [];

            var members = res.Select(m => new MemberViewModel
            {
                Name = m.Name,
                Phone = m.Phone,
                Email = m.Email,
                Photo = m.Photo,
                Gender = m.Gender.ToString(),
                Id = m.Id,
               

            });
            return members;
        }
         
        public bool Create(CreateMemberViewModel cm)
        {
            try
            {


                //check email if found not cerate
                bool emailExist = IsEmailExist(cm.Email);
                if (emailExist) return false;
                bool phoneExist = IsPhoneExist(cm.Phone);
                if (phoneExist) return false;
                var photoName = attachmentService.Upload("members", cm.Photo);
                if (string.IsNullOrEmpty(photoName)) return false;

                var member = new Member
                {
                    Name = cm.Name,
                    Photo = photoName,
                    Phone = cm.Phone,
                    Email = cm.Email,
                    DateOfBirth = cm.BirthOfDate,
                    Gender = cm.Gender,
                    Address = new Address
                    {
                        BulidingNumber = cm.BuildingNumber,
                        City = cm.City,
                        Street = cm.Street,
                    },
                    HealthRecord = new HealthRecord
                    {
                        Height = cm.HealthRecord.Height,
                        Weight = cm.HealthRecord.Weight,
                        BloodType = cm.HealthRecord.BloodType,
                        Note = cm.HealthRecord.Note,

                    },




             
                };

                unitOfWork.GetRepository<Member>().Add(member);

                var isCreated= unitOfWork.SaveChanges() > 0;
                if (!isCreated)
                {
                    attachmentService.Delete("member", member.Photo);
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;

            }


        }

        MemberViewModel? IMemberService.GetMemberDetails(int id)
        {
            if (id <= 0) return null;
            var member = unitOfWork.GetRepository<Member>().Get(id);
            if (member == null) return null;
            var memberViewModel = new MemberViewModel
            {
                Name = member.Name,
                Phone = member.Phone,
                Email = member.Email,
                Photo = member.Photo,
                DateOfBirth = member.DateOfBirth.ToShortDateString(),
                Gender = member.Gender.ToString(),
                Address = $"{member.Address.BulidingNumber}-{member.Address.Street}-{member.Address.City}"
            };

            var ms = unitOfWork.GetRepository<Membership>().GetAll(x => x.MemberId == id && x.Status == "Active").FirstOrDefault();
            if (ms is not null)
            {
                memberViewModel.MembershipEndDate = ms.EndDate.ToShortDateString();
                memberViewModel.MembershipStartDate = ms.CreatedAt.ToShortDateString();
                var plan =unitOfWork.GetRepository<Plan>().Get(ms.PlanId);
                if (plan != null)
                {
                    memberViewModel.PlanName = plan.Name;
                }
            }

            return memberViewModel;

        }
        public HealthRecordViewModel GetHealthRecord(int id)
        {
            var healthRecord = unitOfWork.GetRepository<HealthRecord>().Get(id);
            if (healthRecord is null) return null;
            return new HealthRecordViewModel
            {
                Note = healthRecord.Note,
                Weight = healthRecord.Weight,
                Height = healthRecord.Height,
                BloodType = healthRecord.BloodType,
            };


            //if (id <= 0) return null;
            //var member= MemberRepo.Get(id);
            //if (member is null) return null;
            //var HealthRecordViewModel = new HealthRecordViewModel
            //{
            //    Note = member.HealthRecord.Note,
            //    Weight = member.HealthRecord.Weight,
            //    Height = member.HealthRecord.Height,
            //    BloodType = member.HealthRecord.BloodType,
            //};
            //return HealthRecordViewModel;
        }
        public MemberToUpdateViewModel GetMemberToUpdate(int id)
        {
            if (id <= 0) return null;
            var member = unitOfWork.GetRepository<Member>().Get(id);
            return new MemberToUpdateViewModel
            {
                Name = member.Name,
                Photo = member.Photo,
                Email = member.Email,
                Phone = member.Phone,
                BuildingNumber = member.Address.BulidingNumber,
                City = member.Address.City,
                Street = member.Address.Street,
            };
        }
        public bool UpdateMember(int id, MemberToUpdateViewModel updateMemberViewModel)
        {
            try
            {

                var constraint = unitOfWork.GetRepository<Member>().GetAll(m => m.Email == updateMemberViewModel.Email&& m.Phone==updateMemberViewModel.Phone && m.Id != id);
                if (constraint.Any())
                {
                    return false;
                }

                var member = unitOfWork.GetRepository<Member>().Get(id);
                member.Email = updateMemberViewModel.Email;
                member.Phone = updateMemberViewModel.Phone;
                member.Address.BulidingNumber = updateMemberViewModel.BuildingNumber;
                member.Address.City = updateMemberViewModel.City;
                member.Address.Street = updateMemberViewModel.Street;

                member.UpdatedAt = DateTime.Now;
                unitOfWork.GetRepository<Member>().Update(member);
                return unitOfWork.SaveChanges() > 0;
            }
            catch (Exception ex)
            {
                return false;
            }

        }
        public bool RemoveMember(int id)
        {
            if (id <= 0) return false;
            var member = unitOfWork.GetRepository<Member>().Get(id);
            if (member is null) return false;
            var hasActiveMemberSession = unitOfWork.GetRepository<MemberSession>().GetAll(x => x.MemberId == id && x.Session.StartDate > DateTime.Now).Any();
            if (hasActiveMemberSession) return false;
            var membership = unitOfWork.GetRepository<Membership>().GetAll(x => x.MemberId == id);
            try
            {
                if (membership.Any())
                {
                    foreach (var ms in membership)
                    {
                        unitOfWork.GetRepository<Membership>().Delete(ms.Id);
                    }
                }
                unitOfWork.GetRepository<Member>().Delete(id);
                var isDeleted= unitOfWork.SaveChanges() > 0;
                if (isDeleted)
                {
                    attachmentService.Delete("members", member.Photo);
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }

        }
        #region Helper Method
        bool IsEmailExist(string email)
        {
            return unitOfWork.GetRepository<Member>().GetAll(m => m.Email == email).Any();
        }
        bool IsPhoneExist(string phone)
        {
            return unitOfWork.GetRepository<Member>().GetAll(m => m.Phone == phone).Any();
        }
        #endregion
    }
}
