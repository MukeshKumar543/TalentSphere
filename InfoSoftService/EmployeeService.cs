using System.Net;
using InfoSoftAbstraction.IRepository;
using InfoSoftAbstraction.IService;
using InfoSoftCommon.ApiResponses;
using InfoSoftModel;
using InfoSoftRepository;
namespace InfoSoftService
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;
        public EmployeeService(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }
        public async Task<ApiResponse<List<EmployeeModel>>> GetEmployee()
        {
            var employee = await _employeeRepository.GetEmployee();
            return new ApiResponse<List<EmployeeModel>>
            {
                ResponseCode = HttpStatusCode.OK,
                Success = true,
                Data = employee,
                Message = "Employee list fetched successfully",
                TotalCount = employee.Count
            };
        }

        public async Task<ApiResponse<int>> AddEmployee(EmployeeModel employee)
        {
            return await _employeeRepository.AddEmployee(employee);
        }

        public async Task<EmployeeModel> GetEmployeeById(int Id)
        {
            return await _employeeRepository.GetEmployeeById(Id);
        }

        public async Task<ApiResponse<bool>> DeleteById(int id, bool isActive)
        {
            return await _employeeRepository.DeleteById(id, isActive);
        }
    }
}
