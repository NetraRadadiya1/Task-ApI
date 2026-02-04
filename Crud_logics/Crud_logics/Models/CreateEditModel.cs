using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crud_logics.Models
{
    public class CreateEditModel
    {
        [Key]
        public int EmployeeId { get; set; }
        [Display(Name ="Full Name")]
        [Required(ErrorMessage ="Full Name is required")]
        public  string FullName { get; set; } = string.Empty;

        [Display(Name ="User Name")]
        [Required(ErrorMessage ="User Name is required")]
        public  string UserName { get; set; } = string.Empty;

        [Display(Name = "Email : ")]
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invelid email address fromat.")]
        [RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$", ErrorMessage = "Please enter a valid email address.")]
        public  string Email { get; set; } = string.Empty;

        //[NotMapped]
        //[Display(Name="Image Profile")]
        //public IFormFile? ImagePath { get; set; }

        [Display(Name = "Mobile Number : ")]
        [Required(ErrorMessage = "Mobile Number is required.")]
        [Range(1000000000L, 9999999999L, ErrorMessage = "Mobile Number must be exactly 10 digits.")]
        public  string MobileNumber { get; set; } = string.Empty;
        [Display(Name = "Joining Date : ")]
        [Required(ErrorMessage = "Joining Data is required")]
        [DataType(DataType.Date)]
        public DateTime JoiningDate { get; set; } 
        [Display(Name = "Position : ")]
        [Required(ErrorMessage = "Position is required")]
        public  string Position { get; set; } = string.Empty;

        [Display(Name = "Country Name : ")]
        [Required(ErrorMessage = "Country Name is required")]
        public int CountryId { get; set; }

        [Display(Name = "State Name : ")]
        [Required(ErrorMessage = "State Name is required")]
        public int StateId { get; set; }

        [Display(Name = "City Name : ")]
        [Required(ErrorMessage = "City Name is required")]
        public int CityId { get; set; }
        public string? Imageshow { get; set; }
    }
}
