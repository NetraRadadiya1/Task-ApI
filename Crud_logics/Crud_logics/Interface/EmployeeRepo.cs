using Crud_logics.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Crud_logics.Interface
{
    public class EmployeeRepo(IConfiguration configuration) : IEmployeeRepo
    {
        private readonly IConfiguration _configuration = configuration;

        // All Employee
        public List<IndexModel> GetAllmployee()
        {
            List<IndexModel> employee = [];

            using SqlConnection connection = new(_configuration.GetConnectionString("DefaultConnection"));
            SqlCommand command = new("GetAllEmployees", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            SqlDataAdapter adapter = new(command);
            DataTable dataTable = new();

            connection.Open();
            adapter.Fill(dataTable);
            connection.Close();
            foreach (DataRow data in dataTable.Rows)
            {
                employee.Add(new IndexModel
                {
                    EmployeeId = Convert.ToInt32(data["EmployeeId"]),
                    FullName = data["FullName"]?.ToString() ?? "",
                    UserName = data["UserName"]?.ToString() ?? "",
                    Email = data["Email"]?.ToString() ?? "",
                    ImagePath = data["ImagePath"]?.ToString() ?? "",

                    MobileNumber = data["MobileNumber"]?.ToString() ?? "",
                    JoiningDate = Convert.ToDateTime(data["JoiningDate"]),
                    Position = data["Position"]?.ToString() ?? "",
                    CountryName = data["CountryName"]?.ToString() ?? "",
                    StateName = data["StateName"]?.ToString() ?? "",
                    CityName = data["CityName"]?.ToString() ?? ""
                });
            }

            return employee;
        }
        // Get All Employee


        // Add New Employee
        public void AddNewEmployee(CreateEditModel model, string imagepath)
        {

            using SqlConnection connection = new(_configuration.GetConnectionString("DefaultConnection"));

            SqlCommand command = new("AddNewEmployee", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.AddWithValue("@FullName", model.FullName);
            command.Parameters.AddWithValue("@UserName", model.UserName);
            command.Parameters.AddWithValue("@Email", model.Email);
            command.Parameters.AddWithValue("@ImagePath", imagepath);
            command.Parameters.AddWithValue("@MobileNumber", model.MobileNumber);
            command.Parameters.AddWithValue("@JoiningDate", model.JoiningDate);
            command.Parameters.AddWithValue("@Position", model.Position);
            command.Parameters.AddWithValue("@CityId", model.CityId);

            connection.Open();
            command.ExecuteNonQuery();
        }
        // Add New Employee 


        // Country, State , City Logic
        public List<CountryModel> GetCountries()
        {
            List<CountryModel> countries = [];

            using SqlConnection connection = new(_configuration.GetConnectionString("DefaultConnection"));

            SqlCommand command = new("CountryDropdown", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            connection.Open();
            SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                countries.Add(new CountryModel
                {
                    CountryId = Convert.ToInt32(reader["CountryId"]),
                    CountryName = reader["CountryName"].ToString() ?? ""
                });
            }

            return countries;
           
        }

        public List<StateModel> GetStates(int id)
        {
            List<StateModel> states = [];

            using SqlConnection connection = new(_configuration.GetConnectionString("DefaultConnection"));
            SqlCommand command = new("StateDropdown", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.AddWithValue("@CountryId", id);

            connection.Open();
            SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                states.Add(new StateModel
                {
                    StateId = Convert.ToInt32(reader["StateId"]),
                    StateName = reader["StateName"].ToString()?? ""
                });
            }

            return states;
        }

        public List<CityModel> GetCities(int id)
        {
            List<CityModel> cities = [];

            using SqlConnection connection = new(_configuration.GetConnectionString("DefaultConnection"));

            SqlCommand command = new("CityDropdown", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.AddWithValue("@StateId", id);

            connection.Open();
            SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                cities.Add(new CityModel
                {
                    CityId = Convert.ToInt32(reader["CityId"]),
                    CityName = reader["CityName"].ToString()?? ""
                });
            }

            return cities;
        }
        // Country, State , City logic



        // Check Duplicate Date for New Employee and Edit Employee Details
        public string CheckDuplicateDataCreate(string UserName, string Email, string MobileNumber)
        {
            using SqlConnection connection = new(_configuration.GetConnectionString("DefaultConnection"));

            SqlCommand command = new("DuplicateData", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@Email", Email);
            command.Parameters.AddWithValue("@MobileNumber", MobileNumber);

            connection.Open();
            return Convert.ToString(command.ExecuteScalar()) ?? "";
        }

        public string CheckDuplicateDataByID(int EmployeeId, string UserName, string Email, string MobileNumber)
        {
            using SqlConnection connection = new(_configuration.GetConnectionString("DefaultConnection"));

            SqlCommand command = new("DuplicateDataId", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.AddWithValue("@EmployeeId", EmployeeId);
            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@Email", Email);
            command.Parameters.AddWithValue("@MobileNumber", MobileNumber);

            //return Convert.ToString(command.ExecuteScalar()) ?? "";
            connection.Open();
            return Convert.ToString(command.ExecuteScalar()) ?? "";

        }

        // Chech Duplicate Data for New Employee and Edit Employee Details




        // Update Employee Details
        public void EditEmployeeData(CreateEditModel model, string imagepath)
        {
            using SqlConnection connection = new(_configuration.GetConnectionString("DefaultConnection"));

            SqlCommand command = new("EditEmployee", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.AddWithValue("@EmployeeId", model.EmployeeId);
            command.Parameters.AddWithValue("@FullName", model.FullName);
            command.Parameters.AddWithValue("@UserName", model.UserName);
            command.Parameters.AddWithValue("@Email", model.Email);
            command.Parameters.AddWithValue("@ImagePath", imagepath);
            command.Parameters.AddWithValue("@MobileNumber", model.MobileNumber);
            command.Parameters.AddWithValue("@JoiningDate", model.JoiningDate);
            command.Parameters.AddWithValue("@Position", model.Position);
            command.Parameters.AddWithValue("@CityId", model.CityId);

            connection.Open();
            command.ExecuteNonQuery();
           

        }


        public CreateEditModel GetUpdateEmployee(int id)
        {
            CreateEditModel employee = new();

            using SqlConnection connection = new(_configuration.GetConnectionString("DefaultConnection"));

            SqlCommand command = new("EditEmployeeId", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.AddWithValue("@EmployeeId", id);

            connection.Open();
            SqlDataReader reader = command.ExecuteReader();

            if (reader.Read())
            {
                employee.EmployeeId = Convert.ToInt32(reader["EmployeeId"]);
                employee.FullName = reader["FullName"]?.ToString() ?? "";
                employee.UserName = reader["UserName"]?.ToString() ?? "";
                employee.Email = reader["Email"]?.ToString() ?? "";
                employee.Imageshow = reader["ImagePath"]?.ToString();
                employee.MobileNumber = reader["MobileNumber"]?.ToString() ?? "";
                employee.JoiningDate = Convert.ToDateTime(reader["JoiningDate"]);
                employee.Position = reader["Position"]?.ToString() ?? "";
                employee.CountryId = Convert.ToInt32(reader["CountryId"]);
                employee.StateId = Convert.ToInt32(reader["StateId"]);
                employee.CityId = Convert.ToInt32(reader["CityId"]);
            }
          
            return employee;
        }

        // Update Employee Details


        // Get one Employee Details By Id [Delete and Details Page]
        public EmployeeModel FindById(int id)
        {
            EmployeeModel employee = new();

            SqlConnection connection = new(_configuration.GetConnectionString("DefaultConnection"));
            SqlCommand command = new("GetDetailEmployee" ,connection) 
            { 
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.AddWithValue("@EmployeeId", id);
            connection.Open();

            SqlDataReader reader = command.ExecuteReader();

            if(reader.Read())
            {
                employee.EmployeeId = Convert.ToInt32(reader["EmployeeId"]);
                employee.FullName = reader["FullName"].ToString() ?? "";
                employee.UserName = reader["UserName"].ToString() ?? "";
                employee.Email = reader["Email"].ToString() ?? "";
                employee.ImagePath = reader["ImagePath"].ToString() ?? "";
                employee.MobileNumber = reader["MobileNumber"].ToString() ?? "";
                employee.JoiningDate = Convert.ToDateTime(reader["JoiningDate"]);
                employee.Position = reader["Position"].ToString() ?? "";
                employee.CountryName = reader["CountryName"].ToString() ?? "";
                employee.StateName = reader["StateName"].ToString() ?? "";
                employee.CityName = reader["CityName"].ToString() ?? "";
            }

            return employee;
        }
        // Get one Employee Details By Id [Delete and Detail Page]

        // Delete Employee By Id
       
        public void DeleteEmployee(int EmployeeId)
        {
            using SqlConnection connection =
                new(_configuration.GetConnectionString("DefaultConnection"));

            using SqlCommand command =
                new("DeleteEmployee", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

            command.Parameters.AddWithValue("@EmployeeId", EmployeeId);

            connection.Open();
            command.ExecuteNonQuery();
        }

        // Delete Employee By Id


        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }
}
