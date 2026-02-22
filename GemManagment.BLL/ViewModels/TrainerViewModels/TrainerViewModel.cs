using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagment.BLL.ViewModels.TrainerViewModels
{
   public class TrainerViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Eamil { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string Specialization { get; set; } = null!;

    }
}
