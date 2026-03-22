using InfoSoftCommon.ApiResponses;
using InfoSoftModel;

namespace InfoSoftAbstraction.IService
{
    public interface IDepartmentService
    {
        Task<ApiResponse<List<Department>>> GetDepartment();
        Task<ApiResponse<int>> AddDepartment(Department department);
        Task<Department> GetDepartmentById(int Id);
        Task<ApiResponse<bool>> DeleteById(int Id, bool isActive);
        Task<ApiResponse<int>> CheckDuplicateDept(string DepartmentName);
    }
}
