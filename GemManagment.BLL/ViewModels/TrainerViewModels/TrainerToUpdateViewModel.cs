using GymManagment.DAL.Entites.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace GymManagment.BLL.ViewModels.TrainerViewModels
{
    public class TrainerToUpdateViewModel
    {
        public string Name { get; set; } = null!;
        [Required(ErrorMessage = "Phone is Required")]
        [Phone(ErrorMessage ="Invalid Phone Number")]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Phone Number Must Be  Valid  Egyption PhoneNumber")]
        
        public string Phone { get; set; }
        [EmailAddress(ErrorMessage ="Invalid Email Format")]
        [Required(ErrorMessage ="Email is Required")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Buliding Number is Required")]
        [Range(1,int.MaxValue,ErrorMessage ="Buliding Number MUST BE Greater Then 0")]
        public int BulidingNumber { get; set; }
        [Required(ErrorMessage = "City is Required")]
        [StringLength(30, MinimumLength = 2, ErrorMessage = "City Must be Between 2 and 30")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "City Contain Only Letter and Spaces")]
        public string City { get; set; }
        [Required(ErrorMessage = "Street is Required")]
        [StringLength(30, MinimumLength = 2, ErrorMessage = "Street Must be Between 2 and 30")]
        public string Street { get; set; }
        public Specialties Specialties { get; set; } 
    }
}
