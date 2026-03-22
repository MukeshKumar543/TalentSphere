using InfoSoftCommon.ApiResponses;
using InfoSoftModel;

namespace InfoSoftAbstraction.IRepository
{
    public interface IEmployeeRepository
    {
        Task<List<EmployeeModel>> GetEmployee();
        Task<ApiResponse<int>> AddEmployee(EmployeeModel employee);
        Task<EmployeeModel> GetEmployeeById(int Id);
        Task<ApiResponse<bool>> DeleteById(int Id, bool isActive);

    }
}
