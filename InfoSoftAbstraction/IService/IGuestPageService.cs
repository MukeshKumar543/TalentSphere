using InfoSoftCommon.ApiResponses;
using InfoSoftModel;

namespace InfoSoftAbstraction.IService
{
    public interface IGuestPageService
    {
        Task<ApiResponse<List<GuestPageModel>>> GetAllGuest();
        Task<ApiResponse<int>> AddGuest(GuestPageModel guest);
        //Task<StateModel> GetStateById(int Id);
        //Task<ApiResponse<bool>> DeleteById(int Id, bool isActive);
    }
}
