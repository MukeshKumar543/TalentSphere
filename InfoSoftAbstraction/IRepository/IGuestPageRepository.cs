using InfoSoftCommon.ApiResponses;
using InfoSoftModel;

namespace InfoSoftAbstraction.IRepository
{
    public interface IGuestPageRepository
    {
        Task<List<GuestPageModel>> GetAllGuest();
        Task<ApiResponse<int>> AddGuest(GuestPageModel guest);
        Task<GuestPageModel> GetGuestById(int Id);
        //Task<ApiResponse<bool>> DeleteById(int Id, bool isActive);




    }
}
