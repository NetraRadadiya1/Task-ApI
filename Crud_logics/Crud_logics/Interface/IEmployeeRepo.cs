using Crud_logics.Models;

namespace Crud_logics.Interface
{
    public interface IEmployeeRepo : IDisposable
    {
        List<IndexModel> GetAllmployee();

        void AddNewEmployee(CreateEditModel model , string imagepath);
        List<CountryModel> GetCountries();
        List<StateModel> GetStates(int id);
        List<CityModel> GetCities(int id);
        string CheckDuplicateDataCreate(string UserName, string Email, string MobileNumber);

        EmployeeModel FindById(int id);
        void EditEmployeeData(CreateEditModel model, string imagepath);
        CreateEditModel GetUpdateEmployee(int id);
        void DeleteEmployee(int EmployeeId);
        string CheckDuplicateDataByID(int EmployeeId, string UserName, string Email, string MobileNumber);
    }
}
