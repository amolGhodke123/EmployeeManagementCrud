using EmployeeManagement_Business.Interfaces;
using EmployeeManagement_Business.Services;
using EmployeeManagement_Models.DTOs;
using EmployeeManagement_Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace EmployeeManagement_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize]
    public class EmployeeController : ControllerBase
    {

        //First git commit on new branch
        private readonly IEmployeeService employeeService;
        private readonly ILogger<EmployeeController> logger;
        public EmployeeController(IEmployeeService employeeService, ILogger<EmployeeController> logger)
        {
            this.employeeService = employeeService;
            this.logger = logger;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                var employees = employeeService.GetAll();
                return Ok(employees);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error while retrieving employees.");
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An error occurred while retrieving employees." });
            }

        }
        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Employee id must be greater than zero." });
            }
            try
            {
                var employee = employeeService.GetById(id);
                if (employee is null)
                {
                    return NotFound(new { message = $"Employee with id:{id} was not found." });
                }
                return Ok(employee);

            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error while retrieving employee {EmployeeId}.", id);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "An error occurred while retrieving the employee." });
            }
        }

        [HttpPost]
        public IActionResult Create([FromBody] EmployeeRequest employeeRequest)
        {
            if (string.IsNullOrWhiteSpace(employeeRequest.Name) ||
                string.IsNullOrWhiteSpace(employeeRequest.Department) ||
                string.IsNullOrWhiteSpace(employeeRequest.Email))
            {
                return BadRequest(new { message = "Name, email, and department are required." });
            }
            if (employeeRequest.Salary <= 0)
            {
                return BadRequest(new { message = "Salary cannot be negative." });
            }
            try
            {
                var employee = new Employee
                {
                    Name = employeeRequest.Name.Trim(),
                    Email = employeeRequest.Email.Trim(),
                    Department = employeeRequest.Department,
                    Salary = employeeRequest.Salary

                };
                int newEmployeeId = employeeService.Add(employee);
                if (newEmployeeId <= 0)
                {
                    logger.LogError("Insert employee stored procedure did not return a valid EmployeeId.");
                    return StatusCode(StatusCodes.Status500InternalServerError,
                        new { message = "Employee could not be created." });
                }
                return CreatedAtAction(
                nameof(GetById),
                new { id = newEmployeeId },
                new { employeeId = newEmployeeId, message = "Employee created successfully." });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error while creating employee.");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "An error occurred while creating the employee." });
            }
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            if (id <= 0)
                return BadRequest(new { message = "Employee ID must be greater than zero." });
            try
            {
                bool isDeleted = employeeService.Delete(id);
                if (!isDeleted)
                {
                    return NotFound(new { message = $"Employee with ID {id} was not found." });

                }
                return Ok(new { message = "Employee deleted successfully." });


            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error while deleting employee {EmployeeId}.", id);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "An error occurred while deleting the employee." });
            }

        }

        [HttpPut("{id:int}")]
        public IActionResult Update(int id, [FromBody] EmployeeRequest request)
        {
            if (id <= 0)
                return BadRequest(new { message = "Employee ID must be greater than zero." });

            if (string.IsNullOrWhiteSpace(request.Name) ||
                string.IsNullOrWhiteSpace(request.Email) ||
                string.IsNullOrWhiteSpace(request.Department))
            {
                return BadRequest(new { message = "Name, email, and department are required." });
            }

            if (request.Salary < 0)
                return BadRequest(new { message = "Salary cannot be negative." });

            try
            {
                // Check existence first so the API can return 404 for an unknown ID.
                if (employeeService.GetById(id) is null)
                    return NotFound(new { message = $"Employee with ID {id} was not found." });

                var employee = new Employee
                {
                    EmployeeId = id,
                    Name = request.Name.Trim(),
                    Email = request.Email.Trim(),
                    Department = request.Department.Trim(),
                    Salary = request.Salary
                };

                bool updated = employeeService.Update(employee);
                if (!updated)
                    return NotFound(new { message = "Employee was not updated. Verify the employee ID." });

                return Ok(new { message = "Employee updated successfully." });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error while updating employee {EmployeeId}.", id);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "An error occurred while updating the employee." });
            }
        }

    }
}
