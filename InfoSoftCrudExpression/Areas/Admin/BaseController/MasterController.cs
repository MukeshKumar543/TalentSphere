using InfoSoftAbstraction.IService;
using InfoSoftModel;
using static InfoSoftModel.StudentRegModel;
using InfoSoftService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InfoSoftCrudExpression.Areas.Admin.BaseController
{
    [Authorize]
    [Area("Admin")]
    public class MasterController : Controller
    {
        private readonly IRoleService _roleService;
        private readonly IDepartmentService _departmentService;
        private readonly ICountryService _countryService;
        private readonly IStateService _stateService;
        private readonly IDistrictService _districtService;
        private readonly IStudentService _studentService;
        public MasterController(IRoleService roleService, ICountryService countryService,IStateService stateService, IStudentService studentService)
        private readonly IDoctorService _doctorservice;
        public MasterController(IRoleService roleService, ICountryService countryService,IStateService stateService, IDoctorService doctorservice)
        {
            _roleService = roleService;
            _countryService = countryService;
            _stateService = stateService;
            _studentService = studentService;
            _doctorservice = doctorservice;
        }
        //Role Get Add Edit Method
        public IActionResult Role()
        {
            return View();
        }
        [AllowAnonymous]
        public async Task<ActionResult> RoleEdit(int id)
        {
            var model = new RoleModel();
            if (id != 0)
            {
                var data = await _roleService.GetRoleById(id);
                return View(data);
            }
            return View("RoleEdit", model);
        }
        //End Role

        //Assign Role Get Add Edit
        //
        public IActionResult AssignRole()
        {
            var model = new RolesModel();

            return View("AssignRole", model);

        }

        #region "Sart Country"

        public IActionResult Country()
        {
            return View();
        }

        public  async Task<ActionResult> Create(int id)
        {
            var model = new CountryModel();
            if (id != 0)
            {
                var data =  await _countryService.GetCountryById(id);
                return View(data);
            }
            return View("Create", model);
        }
        #endregion"End country"



        #region "Sart state"

        public IActionResult State()
        {
            return View();
        }
         
        public async Task<ActionResult> StateEdit(int id)
        {
            var model = new StateModel();
            if (id != 0)
            {
                var data = await _stateService.GetStateById(id);
                return View(data);
            }
            return View("StateEdit", model);
        }
        #endregion"End state"


        #region "District"


        public IActionResult District()
        {
            return View();
        }


        //public async Task<ActionResult> DistrictEdit(int id)
        //{
        //    var model = new DistrictModel();
        //    if (id != 0)
        //    {
        //        var data = await _districtService.GetDistrictById(id);
        //        return View(data);
        //    }
        //    return View("DistrictEdit", model);
        //}
        #endregion "District" 

        public IActionResult GuestDashboard()
        {
            return View();
        } public IActionResult GuestPage()
        {
            return View();
        }

        #region "Sart StudentReg"
        public IActionResult StudentReg()
        {
            return View();
        }
        public async Task<ActionResult> StudentCreate(int id)
        {
            var model = new StudentRegModel();
            if (id != 0)
            {
                var data = await _studentService.GetStudentById(id);
                return View(data);
            }
            return View("StudentCreate", model);
        }

       
        #endregion"End studentReg"


        #region "Hospital Management System
        public IActionResult Doctor()
        {
            return View();
        }
        public async Task<ActionResult> CreateDoctor(int id)
        {
            var model = new DoctorModel();
            if (id != 0)
            {
                var data = await _doctorservice.GetDoctorById(id);
                return View(data);
            }
            return View("CreateDoctor", model);
        }

        #endregion

    }
}
