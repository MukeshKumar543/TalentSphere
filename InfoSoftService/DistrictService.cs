using System.Net;
using InfoSoftCommon.ApiResponses;
using InfoSoftAbstraction.IRepository;
using InfoSoftAbstraction.IService;
using InfoSoftModel;
using InfoSoftRepository;


namespace InfoSoftService
{
    public class DistrictService : IDistrictService
    {
        private readonly IDistrictRepository _districtRepository;
        public DistrictService(IDistrictRepository districtRepository)
        {
            _districtRepository = districtRepository;
        }
        public async Task<ApiResponse<List<DistrictModel>>> GetDistrict()
        {
            var district = await _districtRepository.GetDistrict();
            return new ApiResponse<List<DistrictModel>>
            {
                  ResponseCode = HttpStatusCode.OK,
                  Success = true,
                  Data = district,
                  Message = "State list fetched successfully",
                  TotalCount = district.Count
            };
        }

        //public async Task<ApiResponse<int>> AddState(StateModel state)
        //{
        //    return await _stateRepository.AddState(state);
        //}

        ////public async Task<List<RoleModel>> GetUsersByRole(int RoleId)
        ////{
        ////    return await _roleRepository.GetUsersByRole(RoleId);
        ////}

        //public async Task<DistrictModel> GetDistrictById(int Id)
        //{
        //    return await _districtRepository.GetDistrictById(Id);
        //}

        //public async Task<ApiResponse<bool>> DeleteById(int id, bool isActive)
        //{
        //    return await _departmentRepository.DeleteById(id, isActive);
        //}

    }
}
