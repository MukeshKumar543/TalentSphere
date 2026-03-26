using System.Net;
using InfoSoftCommon.ApiResponses;
using InfoSoftAbstraction.IRepository;
using InfoSoftAbstraction.IService;
using InfoSoftModel;
using InfoSoftRepository;


namespace InfoSoftService
{
    public class GuestPageService : IGuestPageService
    {
        private readonly IGuestPageRepository _guestPageRepository;
        public GuestPageService(IGuestPageRepository guestPageRepository)
        {
            _guestPageRepository = guestPageRepository;
        }
        public async Task<ApiResponse<List<GuestPageModel>>> GetAllGuest()
        {
            var guest = await _guestPageRepository.GetAllGuest();
            return new ApiResponse<List<GuestPageModel>>
            {
                ResponseCode = HttpStatusCode.OK,
                Success = true,
                Data = guest,
                Message = "State list fetched successfully",
                TotalCount = guest.Count
            };
        }

        public async Task<ApiResponse<int>> AddGuest(GuestPageModel guest)
        {
            return await _guestPageRepository.AddGuest(guest);
        }

        //public async Task<List<RoleModel>> GetUsersByRole(int RoleId)
        //{
        //    return await _roleRepository.GetUsersByRole(RoleId);
        //}

        //public async Task<StateModel> GetStateById(int Id)
        //{
        //    return await _stateRepository.GetStateById(Id);
        //}

        //public async Task<ApiResponse<bool>> DeleteById(int id, bool isActive)
        //{
        //    return await _departmentRepository.DeleteById(id, isActive);
        //}

    }
}
