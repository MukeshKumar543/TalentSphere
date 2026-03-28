using InfoSoftAbstraction.IService;
using InfoSoftModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InfoSoftCrudExpression.Areas.Admin.BaseController
{
    [Authorize]
    [Area("Admin")]
    public class EmployeeController : Controller
    {
        private readonly IEmployeeService _employeeService;

        public EmployeeController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

       
        public async Task<IActionResult> Index()
        {
            return View();
        }

        


        [HttpGet]
        public async Task<ActionResult> Edit(int id)
        {
            var model = new EmployeeModel();
            if (id !=0)
            {
                var data = await _employeeService.GetEmployeeById(id);
                return View(data);
            }
            return View("Edit", model);
        }

        [HttpGet]
        public async Task<ActionResult> Test()
        {
           
            return View();
        }

        [HttpGet]
        public async Task<ActionResult> Test2()
        {

            return View();
        }


        public async Task<ActionResult> Test3()
        {

            return View();
        }
    }
}
