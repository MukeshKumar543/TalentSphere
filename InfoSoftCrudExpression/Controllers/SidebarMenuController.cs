using InfoSoftAbstraction.IService;
using InfoSoftService;
using InfoSoftModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
namespace InfoSoftCrudExpression.Controllers
{
    public class SidebarMenuController : Controller
    {
        private readonly ISidebarMenuService _sidebarmenuService;

        public SidebarMenuController(ISidebarMenuService sidebarmenuService)
        {
            this._sidebarmenuService = sidebarmenuService;
        }
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Index()
        {
            return View();
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<JsonResult> Sidebar()
        {
            var data = await _sidebarmenuService.GetSidebar();
            return Json(data);
        }
      
        [HttpGet]
        public async Task<ActionResult> Edit(int id)
        {
            var model = new SidebarMenuModel();
            if (id != 0)
            {
                var data = await _sidebarmenuService.GetSidebarMenuById(id);
                return View(data);
            }
            return View("Edit", model);
        }


        [HttpPost]
        public async Task<ActionResult> Edit(SidebarMenuModel sidebarmenu)
        {
            //  var userId = HttpContext.Session.GetInt32("UserId") ?? 0;
            var data = await _sidebarmenuService.AddSidebarMenu(sidebarmenu);
            if (data < 0)
            {
                return View(sidebarmenu);
            }
            return RedirectToAction("Index");
        }


    }
}
