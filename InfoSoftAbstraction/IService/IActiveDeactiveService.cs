using InfoSoftCommon.ApiResponses;
using InfoSoftModel;

namespace InfoSoftAbstraction.IService
{
    public interface IActiveDeactiveService
    {
        Task<ApiResponse<bool>> DeleteById(ActiveDeactiveModel status);
    }
}
