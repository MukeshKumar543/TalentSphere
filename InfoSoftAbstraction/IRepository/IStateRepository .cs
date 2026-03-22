using InfoSoftCommon.ApiResponses;
using InfoSoftModel;

namespace InfoSoftAbstraction.IRepository
{
    public interface IStateRepository
    {
        Task<List<StateModel>> GetState();
        Task<ApiResponse<int>> AddState(StateModel state);
        Task<StateModel> GetStateById(int Id);
        Task<ApiResponse<bool>> DeleteById(int Id, bool isActive);




    }
}
