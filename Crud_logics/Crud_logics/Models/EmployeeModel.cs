using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crud_logics.Models
{
    public class EmployeeModel
    {
        [Key]
        public int EmployeeId { get; set; }
        public  string FullName { get; set; } = string.Empty;

        public  string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is Required")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        [RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$", ErrorMessage = "Please enter a valid email address.")]
        [Remote("IsEmailUnique", "Validation", ErrorMessage = "Email already exists.")]
        public  string Email { get; set; } = string.Empty;

        [Required]
        public  string ImagePath { get; set; } = string.Empty;

        [Display(Name = "Mobile Number")]
        [Required(ErrorMessage = "Mobile Number is required.")]
        [Range(1000000000L, 9999999999L, ErrorMessage = "Mobile Number must be exactly 10 digits.")]
        [Remote("IsMobilNumberUnique", "Validation", ErrorMessage = "Phone Number already exists.")]
        public  string MobileNumber { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Joining Data")]
        [DataType(DataType.Date)]
        public DateTime JoiningDate { get; set; }

        public  string Position { get; set; } = string.Empty;

        public int CityId { get; set; }

        [NotMapped]
        [Display(Name = "Country Name")]
        public string? CountryName { get; set; }

        [NotMapped]
        [Display(Name = "State Name")]
        public string? StateName { get; set; }

        [NotMapped]
        [Display(Name = "City Name")]
        public string? CityName { get; set; }
    }
}
