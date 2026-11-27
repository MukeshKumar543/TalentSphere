using InfoSoftAbstraction.IService;
using InfoSoftModel;
using InfoSoftService;
using Microsoft.AspNetCore.Mvc;

namespace InfoSoftCrudExpression.Areas.Admin.ApiController
{
    [Area("Admin")]
    [Route("api/Admin/[controller]")]
    [ApiController]
    public class CountryApiController : ControllerBase
    {
        private readonly ICountryService _countryService;
        public CountryApiController(ICountryService countryService)
        {
            _countryService = countryService;
        }


        [HttpGet("GetCountry")]

        public async Task<IActionResult> GetCountry()
        {
            try
            {
                var roles = await _countryService.GetCountry();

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

        [HttpGet("GetCountryId")]
        public async Task<IActionResult> GetCountryId(int Id)
        {
            try
            {
                var users = await _countryService.GetCountryById(Id);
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
        public async Task<IActionResult> Save(CountryModel country)
        {
            try
            {
                if (country == null)
                    return BadRequest(new { message = "Role data is required." });

                var result = await _countryService.AddCountry(country);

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
