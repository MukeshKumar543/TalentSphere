using InfoSoftCommon.ApiResponses;
using InfoSoftModel;

namespace InfoSoftAbstraction.IService
{
    public interface IEmployeeService
    {
        Task<ApiResponse<List<EmployeeModel>>> GetEmployee();
       
        Task<ApiResponse<int>> AddEmployee(EmployeeModel employee);
        Task<EmployeeModel> GetEmployeeById(int Id);
        Task<ApiResponse<bool>> DeleteById(int Id, bool isActive);

    }
}
