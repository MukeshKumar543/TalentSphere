using InfoSoftAbstraction.IService;
using InfoSoftModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InfoSoftCrudExpression.Areas.Admin.BaseController
{
    [Authorize]
    [Area("Admin")]
    public class DepartmentController : Controller
    {
        private readonly IDepartmentService _departmentService;

        public DepartmentController(IDepartmentService departmentService)
        {
            _departmentService = departmentService;
        }

        public async Task<IActionResult> Index()
        {
            return View();
        }

        // [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult> Edit(int id)
        {
            var model = new Department();
            if (id != 0)
            {
                var data = await _departmentService.GetDepartmentById(id);
                return View(data);
            }
            return View("Edit", model);
        }


        //[HttpPost]
        //public async Task<ActionResult> Edit(Department department)
        //{
        //    var data = await _departmentService.AddDepartment(department);
        //    if (data < 0)
        //    {
        //        ViewBag.Message = "Email Id Already Exits";
        //        return View(department);
        //    }
        //    return RedirectToAction("Index");
        //}

        //[HttpPost]
        //public async Task<IActionResult> Delete(int id)
        //{
        //    var result = await _departmentService.DeleteById(id);
        //    if (result != null)
        //    {
        //        return Json(new { success = true, message = "Employee deleted successfully." });
        //    }
        //    else
        //    {
        //        return Json(new { success = false, message = "Failed to delete employee." });
        //    }
        //}


    }
}
