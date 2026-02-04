using Crud_logics.Interface;
using Crud_logics.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Crud_logics.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController(IEmployeeRepo employeeRepo) : ControllerBase
    {
        private readonly IEmployeeRepo _employeeRepo = employeeRepo;

        [HttpGet("get-all")]
        public IActionResult GetAllEmployees()
        {
            var result = _employeeRepo.GetAllmployee();
            return Ok(result);
        }

        [ApiExplorerSettings(IgnoreApi = true)]
        [HttpGet("countries")]
        public IActionResult GetCountries()
        {
            return Ok(_employeeRepo.GetCountries());
        }
        

        [ApiExplorerSettings(IgnoreApi = true)]
        [HttpGet("states/{id}")]
        public IActionResult GetStates(int id)
        {
            return Ok(_employeeRepo.GetStates(id));
        }

        [ApiExplorerSettings(IgnoreApi = true)]
        [HttpGet("cities/{id}")]
        public IActionResult GetCities(int id)
        {
            return Ok(_employeeRepo.GetCities(id));
        }

        [ApiExplorerSettings(IgnoreApi = true)]
        [HttpPost("check-duplicate")]
        public IActionResult CheckDuplicateCreate([FromBody] CreateEditModel model)
        {
            var result = _employeeRepo.CheckDuplicateDataCreate(model.UserName, model.Email, model.MobileNumber);

            return Ok(result);
        }

      

        [HttpPost("add")]
        public IActionResult AddEmployee(CreateEditModel model)
        {
            _ = _employeeRepo.CheckDuplicateDataCreate(
                model.UserName,
                model.Email,
                model.MobileNumber
            );

            _employeeRepo.AddNewEmployee(model, model.Imageshow ?? "");
            return Ok("Employee Added Successfully");
        }


        [HttpDelete("delete/{id}")]
        public IActionResult DeleteEmployee(int id)
        {
            if (id <= 0)
                return BadRequest("Invalid Id");

            _employeeRepo.DeleteEmployee(id);
            return Ok("Employee Deleted");
        }

        [HttpGet("detail/{id}")]
        public IActionResult GetEmployeeDetail(int id)
        {
            var employee = _employeeRepo.FindById(id);

            if (employee == null || employee.EmployeeId == 0)
                return NotFound(new { message = "Employee not found" });
            if (employee == null)
                return NotFound();

            return Ok(employee);
        }

        [ApiExplorerSettings(IgnoreApi = true)]
        [HttpPost("check-duplicate-id")]
        public IActionResult CheckDuplicate([FromBody] CreateEditModel model)
        {
            var result = _employeeRepo.CheckDuplicateDataByID(
                model.EmployeeId,
                model.UserName,
                model.Email,
                model.MobileNumber
            );

            return Ok(result);
        }

        [HttpGet("get-update/{id}")]
        public IActionResult GetUpdateEmployee(int id)
        {
            var emp = _employeeRepo.GetUpdateEmployee(id);
          
            if (emp == null || emp.EmployeeId == 0)
                return NotFound();

            return Ok(emp);
        }

        [HttpPut("update")]
        public IActionResult UpdateEmployee([FromBody] CreateEditModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (model.EmployeeId <= 0)
                return BadRequest("Invalid Employee Id");
            _ = _employeeRepo.CheckDuplicateDataByID(
               model.EmployeeId,
               model.UserName,
               model.Email,
               model.MobileNumber
            );//remove unnesasar code


            string imagePath = model.Imageshow ?? "";

            if (string.IsNullOrEmpty(imagePath))
            {
                var oldImage = _employeeRepo.GetUpdateEmployee(model.EmployeeId);
                imagePath = oldImage?.Imageshow ?? "";
            }

            _employeeRepo.EditEmployeeData(model, imagePath?? "");

            return Ok("Employee updated successfully");
        }



    }
}
