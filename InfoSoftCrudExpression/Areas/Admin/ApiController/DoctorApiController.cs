using InfoSoftAbstraction.IService;
using InfoSoftModel;
using InfoSoftService;
using Microsoft.AspNetCore.Mvc;

namespace InfoSoftCrudExpression.Areas.Admin.ApiController
{
    [Area("Admin")]
    [Route("api/Admin/[controller]")]
    [ApiController]
    public class DoctorApiController : ControllerBase
    {
        private readonly IDoctorService _doctorService;
        public DoctorApiController(IDoctorService doctorService)
        {
            _doctorService = doctorService;
        }


        [HttpGet("GetDoctor")]

        public async Task<IActionResult> GetDoctor()
        {
            try
            {
                var roles = await _doctorService.GetDoctor();

                if (roles == null)
                {
                    return NotFound(new { success = false, message = "No roles found" });
                }

                return Ok(roles); // Agar plain list chahiye
                // return Ok(new { success = true, data = roles });  // Agar wrapper chahiye
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpGet("GetDoctorId")]
        public async Task<IActionResult> GetCountryId(int Id)
        {
            try
            {
                var users = await _doctorService.GetDoctorById(Id);
                if (users == null)
                    return NotFound(new { success = false, message = "No users found for this role" });

                return Ok(new { success = true, data = users, message = "Country fetched successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpPost("Save")]
        public async Task<IActionResult> Save([FromBody] DoctorModel doctor)
        {
            try
            {
                if (doctor == null)
                    return BadRequest(new { message = "Doctor data is required." });
                var result = await _doctorService.AddDoctor(doctor);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = "An error occurred while saving the doctor.",
                    details = ex.Message
                });
            }
        }

        //[HttpGet("AssignRoles")]
        //public async Task<IActionResult> AssignRoles(RolesModel roles)
        //{
        //    try
        //    {
        //        var role = await _roleService.AssignRoles(roles);

        //        if (role == null)
        //        {
        //            return NotFound(new { success = false, message = "No roles found" });
        //        }

        //        return Ok(roles); // Agar plain list chahiye
        //        // return Ok(new { success = true, data = roles });  // Agar wrapper chahiye
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new { success = false, message = ex.Message });
        //    }
        //}


    }
}
