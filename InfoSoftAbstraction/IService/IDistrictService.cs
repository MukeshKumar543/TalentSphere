using InfoSoftCommon.ApiResponses;
using InfoSoftModel;

namespace InfoSoftAbstraction.IService
{
    public interface IDistrictService
    {
        Task<ApiResponse<List<DistrictModel>>> GetDistrict();
        //Task<ApiResponse<int>> AddState(StateModel state);
        //Task<DistrictModel> GetDistrictById(int Id);
        //Task<ApiResponse<bool>> DeleteById(int Id, bool isActive);
    }
}
