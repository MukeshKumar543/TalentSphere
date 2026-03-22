using InfoSoftCommon.ApiResponses;
using InfoSoftModel;

namespace InfoSoftAbstraction.IRepository
{
    public interface IDepartmentRepository
    {
        Task<List<Department>> GetDepartment();
        Task<ApiResponse<int>> AddDepartment(Department employee);
        Task<Department> GetDepartmentById(int Id);
        Task<ApiResponse<bool>> DeleteById(int Id, bool isActive);
        Task<ApiResponse<int>> CheckDuplicateDept(string DepartmentName);

    }
}
