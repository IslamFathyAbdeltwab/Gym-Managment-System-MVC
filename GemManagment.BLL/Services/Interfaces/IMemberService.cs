using GymManagment.BLL.ViewModels.MemberViewModels;
using GymManagment.DAL.Entites;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagment.BLL.Services.Interfaces
{
    public interface IMemberService
    {
        IEnumerable<MemberViewModel> GetAll();
        bool Create(CreateMemberViewModel cm);
        MemberViewModel? GetMemberDetails(int id);
        HealthRecordViewModel GetHealthRecord(int id);
        MemberToUpdateViewModel GetMemberToUpdate(int id);
        bool UpdateMember(int id, MemberToUpdateViewModel um);
        bool RemoveMember(int id);
    }
}
