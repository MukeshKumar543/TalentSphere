using InfoSoftAbstraction.IService;
using InfoSoftModel;
using Microsoft.AspNetCore.Mvc;

namespace InfoSoftCrudExpression.Areas.Admin.ApiController
{
    [Area("Admin")]
    [Route("api/Admin/[controller]")]
    [ApiController]
    public class ActiveDeactiveApiController : Controller
    {
        private readonly IActiveDeactiveService _activedeactiveService;
        public ActiveDeactiveApiController(IActiveDeactiveService activedeactiveService)
        {
            this._activedeactiveService = activedeactiveService;
        }

        [HttpPost("ActiveDeactiveById")]
        public async Task<IActionResult> ActiveDeactiveById([FromBody] ActiveDeactiveModel status)
        {
            if (status.id <= 0)
                return BadRequest(new { success = false, message = "Invalid ID." });

            var result = await _activedeactiveService.DeleteById(status);

            if (result == null || !result.Success)
                return NotFound(new { success = false, message = result?.Message ?? "Not found." });

            return Ok(result);
        }

    }
}
