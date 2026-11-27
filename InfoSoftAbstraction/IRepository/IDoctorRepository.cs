using InfoSoftCommon.ApiResponses;
using InfoSoftModel;

namespace InfoSoftAbstraction.IRepository
{
    public interface IDoctorRepository
    {
        Task<List<DoctorModel>> GetDoctor();
        Task<ApiResponse<int>> AddDoctor(DoctorModel doctor);
        Task<DoctorModel> GetDoctorById(int Id);


        // Task<List<RoleModel>> GetUsersByRole(int RoleId);
        // Task<RoleModel> GetRoleById(int Id);
        //// Task<ApiResponse<int>> AssignRoles(RoleModel role);
        // Task<ApiResponse<int>> AssignRoles(RolesModel model);
        //Task<ApiResponse<int>> CheckDuplicateDept(string DepartmentName);

    }
}
