using InfoSoftAbstraction.IRepository;
using InfoSoftAbstraction.IService;
using InfoSoftCommon.ApiResponses;
using InfoSoftModel;

namespace InfoSoftService
{
    public class ProfileService : IProfileService
    {
        private readonly IProfileRepository _profileRepository;
        public ProfileService(IProfileRepository profileRepository)
        {
            _profileRepository = profileRepository;
        }
        //public async Task<List<Department>> GetDepartment()
        //{
        //    return await _departmentRepository.GetDepartment();
        //}

        public async Task<ApiResponse<int>> AddProfile(ProfileModel profile)
        {
            var response = new ApiResponse<int>();

            try
            {
                // Example: save profile and return new profile ID
                int profileId = await _profileRepository.AddProfile(profile);

                response.Success = true;
                response.Data = profileId;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }

            return response;


        }

        public async Task<ProfileModel> GetProfileById(int Id)
        {
            return await _profileRepository.GetProfileById(Id);
        }

        //public async Task<Department> DeleteById(int id)
        //{
        //    return await _departmentRepository.DeleteById(id);
        //}
    }
}
