using InfoSoftAbstraction.IService;
using InfoSoftModel;
using Microsoft.AspNetCore.Mvc;

namespace InfoSoftCrudExpression.Areas.Admin.ApiController
{
    [Area("Admin")]
    [Route("api/Admin/[controller]")]
    [ApiController]
    public class DepartmentApiController : ControllerBase
    {
        private readonly IDepartmentService _departmentService;
        public DepartmentApiController(IDepartmentService departmentService)
        {
            _departmentService = departmentService;
        }

        [HttpGet("GetDepartment")]
        public async Task<IActionResult> GetDepartment()
        {
            var response = await _departmentService.GetDepartment();
            return Ok(response);
        }
        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (id == 0)
                return BadRequest("Invalid department ID.");

            var data = await _departmentService.GetDepartmentById(id);
            if (data == null)
                return NotFound("Department not found.");

            return Ok(data); // returns Department object as JSON
        }

        [HttpPost("Save")]
        public async Task<IActionResult> Save(Department department)
        {
            try
            {
                if (department == null)
                    return BadRequest(new { message = "Department data is required." });

                var result = await _departmentService.AddDepartment(department);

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
                return BadRequest(new { success = false, message = "Invalid department ID." });

            var result = await _departmentService.DeleteById(id, isActive);
            if (result == null || !result.Success)
                return NotFound(new { success = false, message = result?.Message ?? "Department not found." });

            return Ok(result);
        }
        [HttpPost("CheckDuplicateDept")]
        public async Task<IActionResult> CheckDuplicateDept([FromForm] string DepartmentName)
        {
            if (string.IsNullOrWhiteSpace(DepartmentName))
                return BadRequest(new { success = false, message = "DepartmentName Blank." });

            var result = await _departmentService.CheckDuplicateDept(DepartmentName);
            if (result == null || !result.Success)
                return Ok(new { success = false });

            return Ok(result);
        }


    }
}
