using GymManagment.DAL.Entites;
using GymManagment.DAL.Entites.Enums;
//using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace GymManagment.BLL.ViewModels.MemberViewModels
{
    public class CreateMemberViewModel
    {
        [Required(ErrorMessage ="photo is Requierd")]
        
        public Microsoft.AspNetCore.Http.IFormFile Photo { get; set; } = null!;
        [Required(ErrorMessage ="Name is Required")]
        [StringLength(50,MinimumLength =2,ErrorMessage ="Name Must Be Between 2 and 50")]
        [RegularExpression(@"^[a-zA-Z\s]+$",ErrorMessage ="Name Contain Only Letter and Spaces")]
        public string Name { get; set; } = null!;
        [Required(ErrorMessage ="Email is Required")]
        [EmailAddress(ErrorMessage ="Invalid Email Formate")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; } = null!;
        [Required(ErrorMessage ="Phone is Required")]
        [Phone (ErrorMessage ="Invalid Phone Formate")]
        [RegularExpression(@"^(010|011|012|015)\d{8}$",ErrorMessage ="Phone Number Must Be  Valid  Egyption PhoneNumber")]
        [DataType(DataType.PhoneNumber)]
        public string Phone { get; set; } = null!;
        [Required(ErrorMessage ="Date Of Birth is required")]
        [DataType(DataType.Date)]
        public DateOnly BirthOfDate { get; set; }

        [Required(ErrorMessage = "Gender is Required")]
        public Gender Gender { get; set; }

        [Required(ErrorMessage ="Building Number is Required")]
        [Range(1,900,ErrorMessage ="Bulding Number Must Between 1 and 900")]
        public int BuildingNumber { get; set; }
        [Required(ErrorMessage = "Street is Required")]
        [StringLength(30,MinimumLength =2,ErrorMessage ="Street Must be Between 2 and 30")]
        public string Street { get; set; } = null!;
        [Required(ErrorMessage = "City is Required")]
        [StringLength(30, MinimumLength = 2, ErrorMessage = "City Must be Between 2 and 30")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "City Contain Only Letter and Spaces")]

        public string City { get; set; } = null!;
        [Required(ErrorMessage = "Health Record is Required ")]
        public HealthRecordViewModel HealthRecord { get; set; } = null!;





    }
}
