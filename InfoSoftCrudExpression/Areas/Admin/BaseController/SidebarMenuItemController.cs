using InfoSoftAbstraction.IService;
using InfoSoftModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace InfoSoftCrudExpression.Controllers
{
    [Authorize]
    [Area("Admin")]
    public class SidebarMenuItemController : Controller
    {
        private readonly ISidebarMenuItemService _sidebarmenuitemService;

        public SidebarMenuItemController(ISidebarMenuItemService sidebarmenuitemService)
        {
            this._sidebarmenuitemService = sidebarmenuitemService;
        }
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<ActionResult> Edit(int id)
        {
            var model = new SidebarMenuItemModel();
            if (id != 0)
            {
                var data = await _sidebarmenuitemService.GetSidebarMenuItemById(id);
                return View(data);
            }
            return View("Edit", model);
        }


        //[HttpPost]
        //public async Task<ActionResult> Edit(SidebarMenuItemModel sidebarmenuitem)
        //{
        //    //  var userId = HttpContext.Session.GetInt32("UserId") ?? 0;
        //    var data = await _sidebarmenuitemService.AddSidebarMenuItem(sidebarmenuitem);

        //    if (data < 0)
        //    {
        //        return View(sidebarmenuitem);
        //    }
        //    return RedirectToAction("Index");
        //}
        //Menu Permission
        public IActionResult MenuPermission()
        {
            return View();
        }
        //[AllowAnonymous]
        //[HttpGet]
        //public async Task<JsonResult> SubmitPermission()
        //{
        //    var data = await _sidebarmenuitemService.GetMenudata();

        //    return Json(new { success = true, menus = data });
        //}

        public async Task<JsonResult> GetAllUsers()
        {
            var data = await _sidebarmenuitemService.GetAllUsers();

            return Json(data);

        }
        public IActionResult AssignRole()
        {
            var model = new RolesModel();

            return View("AssignRole", model);

        }
        [HttpPost]
        public async Task<ActionResult> AssignRole(RolesModel roles)
        {
            var result = await _sidebarmenuitemService.AssignRole(roles);

            if (result > 0)
            {
                TempData["Success"] = "Roles assigned successfully.";
                return RedirectToAction("AssignRole");
            }

            ModelState.AddModelError("", "Failed to assign roles.");
            return View(roles);

        }
    }
}
