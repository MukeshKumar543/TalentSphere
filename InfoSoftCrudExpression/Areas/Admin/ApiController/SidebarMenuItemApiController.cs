using InfoSoftAbstraction.IService;
using InfoSoftModel;
using InfoSoftService;
using Microsoft.AspNetCore.Mvc;

namespace Areas.Admin.ApiController
{
    [Area("Admin")]
    [Route("api/Admin/[controller]")]
    [ApiController]
    public class SidebarMenuItemApiController : Controller
    {
        private readonly ISidebarMenuItemService _sidebarmenuitemService;
        public SidebarMenuItemApiController(ISidebarMenuItemService _sidebarmenuitemService)
        {
            this._sidebarmenuitemService = _sidebarmenuitemService;
        }
        [HttpGet("MenuDropdown")]
        public async Task<JsonResult> MenuDropdown()
        {
            var data = await _sidebarmenuitemService.MenuDropdown();

            return Json(data);
        }
        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(SidebarMenuItemModel sidebarmenuitem)
        {
            try
            {
                if (sidebarmenuitem == null)
                    return BadRequest(new { message = "Sidebarmenuitem data is required." });

                var result = await _sidebarmenuitemService.AddSidebarMenuItem(sidebarmenuitem);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = "An error occurred while saving the sidebarmenuitem.",
                    details = ex.Message
                });
            }
        }
        [HttpGet("GetMenus")]
        public async Task<JsonResult> GetMenus()
        {
            var data = await _sidebarmenuitemService.GetMenudata();

            return Json(new { success = true, menus = data });
        }
        [HttpGet("GetSidebar")]
        public async Task<IActionResult> GetSidebar()
        {
            var response = await _sidebarmenuitemService.GetSidebar();
             return Ok(response);
           // return Ok(new { data = response });
        }
        [HttpPost("SubmitPermission")]
        public async Task<JsonResult> SubmitPermission([FromBody] PermissionRequest request)
        {
            var data = await _sidebarmenuitemService.SubmitPermission(request);

            return Json(new { success = true, menus = data });
        }
        //[HttpPost("DeleteById")]
        //public async Task<IActionResult> DeleteById([FromBody] ActiveDeactiveModel status)
        //{
        //    if (status.id <= 0)
        //        return BadRequest(new { success = false, message = "Invalid ID." });

        //    var result = await _sidebarmenuitemService.DeleteById(status);

        //    if (result == null || !result.Success)
        //        return NotFound(new { success = false, message = result?.Message ?? "Not found." });

        //    return Ok(result);
        //}

    }
}
