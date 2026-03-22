using InfoSoftCommon.ApiResponses;
using InfoSoftModel;

namespace InfoSoftAbstraction.IRepository
{
    public interface IProfileRepository
    {
      
        Task<int> AddProfile(ProfileModel profile);
        Task<ProfileModel> GetProfileById(int Id);
       
    }
}
