using AutoMapper;
using GymManagment.BLL.ViewModels.SessionViewModel;
using GymManagment.BLL.ViewModels.TrainerViewModels;
using GymManagment.DAL.Entites;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagment.BLL
{
    internal class mappingProfile:Profile
    {
        public mappingProfile()
        {
            CreateMap<Session, SessionViewModel>()
                .ForMember(dest => dest.CategoryName, options =>
                {
                    options.MapFrom(src => src.Category.Name);
                })
                .ForMember(dest => dest.TrainerName, options =>
                {
                    options.MapFrom(sr => sr.Trainer.Name);
                })
                .ForMember(dest => dest.AvailableSlots, option => option.Ignore());

            CreateMap<CreateSessionViewModel, Session>();
            CreateMap<UpdateSessionViewModel, Session>().ReverseMap();
            CreateMap<Category, CategorySelectViewModel>();
            CreateMap<Trainer, TrainerSelectViewModel>();



        }
    }
}
