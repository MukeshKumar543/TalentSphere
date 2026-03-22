using InfoSoftCommon.ApiResponses;
using InfoSoftModel;

namespace InfoSoftAbstraction.IService
{
    public interface IProfileService
    {
        
        
        Task<ApiResponse<int>> AddProfile(ProfileModel profile);
        Task<ProfileModel> GetProfileById(int Id);
        

    }
}
