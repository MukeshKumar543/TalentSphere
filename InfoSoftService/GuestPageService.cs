using System.Net;
using InfoSoftCommon.ApiResponses;
using InfoSoftAbstraction.IRepository;
using InfoSoftAbstraction.IService;
using InfoSoftModel;
using InfoSoftRepository;


namespace InfoSoftService
{
    public class StateService : IStateService
    {
        private readonly IStateRepository _stateRepository;
        public StateService(IStateRepository stateRepository)
        {
            _stateRepository = stateRepository;
        }
        public async Task<ApiResponse<List<StateModel>>> GetState()
        {
            var state = await _stateRepository.GetState();
            return new ApiResponse<List<StateModel>>
            {
                  ResponseCode = HttpStatusCode.OK,
                  Success = true,
                  Data = state,
                  Message = "State list fetched successfully",
                  TotalCount = state.Count
            };
        }

        public async Task<ApiResponse<int>> AddState(StateModel state)
        {
            return await _stateRepository.AddState(state);
        }

        //public async Task<List<RoleModel>> GetUsersByRole(int RoleId)
        //{
        //    return await _roleRepository.GetUsersByRole(RoleId);
        //}

        public async Task<StateModel> GetStateById(int Id)
        {
            return await _stateRepository.GetStateById(Id);
        }

        //public async Task<ApiResponse<bool>> DeleteById(int id, bool isActive)
        //{
        //    return await _departmentRepository.DeleteById(id, isActive);
        //}

    }
}
