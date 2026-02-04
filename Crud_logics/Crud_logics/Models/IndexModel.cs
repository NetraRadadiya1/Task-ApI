namespace Crud_logics.Models
{
    public class IndexModel
    {
        public int EmployeeId { get; set; }
        public required string FullName { get; set; }
        public required string UserName { get; set; }
        public required string Email { get; set; }
        public required string ImagePath { get; set; }
        public required string MobileNumber { get; set; }
        public DateTime JoiningDate { get; set; }
        public required string Position { get; set; }
        public required string CountryName { get; set; }
        public required string StateName { get; set; }
        public required string CityName { get; set; }
    }
}
