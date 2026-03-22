using InfoSoftCommon.ApiResponses;
using InfoSoftModel;

namespace InfoSoftAbstraction.IRepository
{
    public interface IDistrictRepository
    {
        Task<List<DistrictModel>> GetDistrict();
        //Task<ApiResponse<int>> AddState(StateModel state);
        //Task<StateModel> GetDistrictById(int Id);
        //Task<ApiResponse<bool>> DeleteById(int Id, bool isActive);




    }
}
