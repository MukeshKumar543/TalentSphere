using InfoSoftCommon.ApiResponses;
using InfoSoftModel;

namespace InfoSoftAbstraction.IService
{
    public interface IRoleService
    {
        Task<ApiResponse<List<RoleModel>>> GetRole();
        Task<ApiResponse<int>> AddRole(RoleModel role);
        Task<List<RoleModel>> GetUsersByRole(int RoleId);
        Task<RoleModel> GetRoleById(int Id);
        Task<ApiResponse<int>> AssignRoles(RolesModel role);
        //Task<ApiResponse<int>> CheckDuplicateDept(string DepartmentName);
    }
}
