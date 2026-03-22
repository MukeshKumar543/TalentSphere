using InfoSoftCommon.ApiResponses;
using InfoSoftModel;

namespace InfoSoftAbstraction.IService
{
    public interface ICountryService
    {
        Task<ApiResponse<int>> AddCountry(CountryModel country);
        //Task<List<RoleModel>> GetUsersByRole(int RoleId);
        Task<CountryModel> GetCountryById(int Id);
        //Task<List<CountryModel>> GetCountry();

        Task<ApiResponse<List<CountryModel>>> GetCountry();
        //Task<ApiResponse<int>> AssignRoles(RolesModel role);
        //Task<ApiResponse<int>> CheckDuplicateDept(string DepartmentName);
    }
}
