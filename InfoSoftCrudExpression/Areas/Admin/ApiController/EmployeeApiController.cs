using InfoSoftAbstraction.IService;
using InfoSoftModel;
using Microsoft.AspNetCore.Mvc;

namespace InfoSoftCrudExpression.Areas.Admin.ApiController
{
    [Area("Admin")] 
    [Route("api/Admin/[controller]")] 
    [ApiController]
    public class EmployeeApiController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;
        public EmployeeApiController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        [HttpGet("GetEmployee")]
        public async Task<IActionResult> GetEmployee()
        {
            var response = await _employeeService.GetEmployee();
            return Ok(response);
        }
        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (id == 0)
                return BadRequest("Invalid Employee ID.");

            var data = await _employeeService.GetEmployeeById(id);
            if (data == null)
                return NotFound("Employee not found.");

            return Ok(data); // returns Department object as JSON
        }
        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(EmployeeModel employee)
        {
            try
            {
                if (employee == null)
                    return BadRequest(new { message = "Employee data is required." });

                var result = await _employeeService.AddEmployee(employee);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = "An error occurred while saving the department.",
                    details = ex.Message
                });
            }
        }

        [HttpPost("DeleteById/{id}")]
        public async Task<IActionResult> DeleteById(int id, [FromForm] bool isActive)
        {
            if (id <= 0)
                return BadRequest(new { success = false, message = "Invalid Employee ID." });

            var result = await _employeeService.DeleteById(id, isActive);
            if (result == null || !result.Success)
                return NotFound(new { success = false, message = result?.Message ?? "Employee not found." });

            return Ok(result);
        }
    }
}
