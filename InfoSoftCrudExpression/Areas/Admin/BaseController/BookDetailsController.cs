using InfoSoftAbstraction.IService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InfoSoftCrudExpression.Areas.Admin.BaseController
{
   [Authorize]
    public class BookDetailsController : Controller
    {
        private readonly IBookDetailsService _bookDetailsService;

        public BookDetailsController(IBookDetailsService bookDetailsService)
        {
            _bookDetailsService = bookDetailsService;
        }

       
        public async Task<IActionResult> Index()
        {
            return View();
        }

        //[HttpGet]
        //public async Task<JsonResult> GetBookDetails()
        //{
        //    var data = await _bookDetailsService.GetBookDetails();
        //    return Json(data);
        //}


        //[HttpGet]
        //public async Task<ActionResult> Edit(int id)
        //{
        //    var model = new Department();
        //    if (id != 0)
        //    {
        //        var data = await _departmentService.GetDepartmentById(id);
        //        return View(data);
        //    }
        //    return View("Edit", model);
        //}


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
        //    var result = await _employeeService.DeleteById(id);
        //    if (result !=null)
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
