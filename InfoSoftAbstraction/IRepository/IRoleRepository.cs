using InfoSoftCommon.ApiResponses;
using InfoSoftModel;

namespace InfoSoftAbstraction.IRepository
{
    public interface IRoleRepository
    {
        Task<List<RoleModel>> GetRole();
        Task<ApiResponse<int>> AddRole(RoleModel role);
        Task<List<RoleModel>> GetUsersByRole(int RoleId);
        Task<RoleModel> GetRoleById(int Id);
       // Task<ApiResponse<int>> AssignRoles(RoleModel role);
        Task<ApiResponse<int>> AssignRoles(RolesModel model);
        //Task<ApiResponse<int>> CheckDuplicateDept(string DepartmentName);

    }
}
