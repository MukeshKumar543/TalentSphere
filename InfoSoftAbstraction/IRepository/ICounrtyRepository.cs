using InfoSoftCommon.ApiResponses;
using InfoSoftModel;

namespace InfoSoftAbstraction.IRepository
{
    public interface ICountryRepository
    {
        Task<List<CountryModel>> GetCountry();
        Task<ApiResponse<int>> AddCountry(CountryModel country);
        Task<CountryModel> GetCountryById(int Id);

        


        // Task<List<RoleModel>> GetUsersByRole(int RoleId);
        // Task<RoleModel> GetRoleById(int Id);
        //// Task<ApiResponse<int>> AssignRoles(RoleModel role);
        // Task<ApiResponse<int>> AssignRoles(RolesModel model);
        //Task<ApiResponse<int>> CheckDuplicateDept(string DepartmentName);

    }
}
