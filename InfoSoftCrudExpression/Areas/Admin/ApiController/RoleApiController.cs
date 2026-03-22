using InfoSoftAbstraction.IService;
using InfoSoftModel;
using InfoSoftService;
using Microsoft.AspNetCore.Mvc;

namespace InfoSoftCrudExpression.Areas.Admin.ApiController
{
    [Area("Admin")]
    [Route("api/Admin/[controller]")]
    [ApiController]
    public class RoleApiController : ControllerBase
    {
        private readonly IRoleService _roleService;
        public RoleApiController(IRoleService roleService)
        {
            _roleService = roleService;
        }

       

        [HttpGet("GetRoles")]
        public async Task<IActionResult> GetRoles()
        {
            try
            {
                var roles = await _roleService.GetRole();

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

        [HttpGet("GetUsersByRole")]
        public async Task<IActionResult> GetUsersByRole(int roleId)
        {
            try
            {
                var users = await _roleService.GetUsersByRole(roleId);
                if (users == null )
                    return NotFound(new { success = false, message = "No users found for this role" });

                return Ok(new { success = true, data = users, message = "Users fetched successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpPost("Save")]
        public async Task<IActionResult> Save(RoleModel role)
        {
            try
            {
                if (role == null)
                    return BadRequest(new { message = "Role data is required." });

                var result = await _roleService.AddRole(role);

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


        [HttpGet("AssignRoles")]
        public async Task<IActionResult> AssignRoles(RolesModel roles)
        {
            try
            {
                var role = await _roleService.AssignRoles(roles);

                if (role == null)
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


    }
}
