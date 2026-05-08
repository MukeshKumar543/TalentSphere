using InfoSoftAbstraction.IService;
using InfoSoftModel;
using InfoSoftService;
using Microsoft.AspNetCore.Mvc;

namespace InfoSoftCrudExpression.Areas.Admin.ApiController
{
    [Area("Admin")]
    [Route("api/Admin/[controller]")]
    [ApiController]
    public class GuestPageApiController : ControllerBase
    {
        private readonly IGuestPageService _guestPageService;
        public GuestPageApiController(IGuestPageService guestPageService)
        {
            _guestPageService = guestPageService;
        }
        [HttpGet("GetAllGuest")]
        public async Task<IActionResult> GetAllGuest()
        {
            try
            {
                var roles = await _guestPageService.GetAllGuest();

                if (roles == null)
                {
                    return NotFound(new { success = false, message = "No roles found" });
                }

                return Ok(roles); 
               
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        //[HttpGet("GetStateId")]
        //public async Task<IActionResult> GetCountryId(int Id)
        //{
        //    try
        //    {
        //        var users = await _stateService.GetCById(Id);
        //        if (users == null)
        //            return NotFound(new { success = false, message = "No users found for this role" });

        //        return Ok(new { success = true, data = users, message = "Country fetched successfully" });
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new { success = false, message = ex.Message });
        //    }
        //}

        [HttpPost("Edit")]
        public async Task<IActionResult> Edit([FromBody]GuestPageModel guest)
        {
            try
            {
                if (guest == null)
                    return BadRequest(new { message = "Role data is required." });

                var result = await _guestPageService.AddGuest(guest);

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
        [HttpPost("Save")]
        public async Task<IActionResult> Save(GuestPageModel guest)
        {
            try
            {
                if (guest == null)
                    return BadRequest(new { message = "Role data is required." });

                var result = await _guestPageService.AddGuest(guest);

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
        [HttpPost("GetGuestById")]
        public async Task<IActionResult> GetGuestById([FromForm] int Id)
        {
            try
            {
                if (Id  == null || Id==0)
                    return BadRequest(new { message = "Role data is required." });
                var result = await _guestPageService.GetGuestById(Id);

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


        //[HttpPost("DeleteById/{id}")]
        //public async Task<IActionResult> DeleteById(int id, [FromForm] bool isActive)
        //{
        //    if (id <= 0)
        //        return BadRequest(new { success = false, message = "Invalid department ID." });

        //    var result = await _stateService.DeleteById(id, isActive);
        //    if (result == null || !result.Success)
        //        return NotFound(new { success = false, message = result?.Message ?? "Department not found." });

        //    return Ok(result);
        //}



    }
}
