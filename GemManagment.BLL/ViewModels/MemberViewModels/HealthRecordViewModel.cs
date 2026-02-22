using GymManagment.DAL.Entites.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace GymManagment.BLL.ViewModels.MemberViewModels
{
    public class HealthRecordViewModel
    {
        [Required(ErrorMessage ="Height is Required")]
        [Range(30,300,ErrorMessage ="Heigth Must be Between 30 and 300cm")]
        public decimal Height { get; set; }
        [Required(ErrorMessage = "Weight is Required")]
        [Range(10, 400, ErrorMessage = "Weight Must be Between 30 and 300cm")]
        public decimal Weight { get; set; }
        [Required(ErrorMessage ="Blood Type IS Required")]
        [StringLength(3,ErrorMessage ="Blood Type Must be 3 or less characters")]
        public string BloodType { get; set; }
        public string? Note     { get; set; }

    }
}
