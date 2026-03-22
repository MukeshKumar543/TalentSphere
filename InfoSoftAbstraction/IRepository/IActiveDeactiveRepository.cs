using InfoSoftCommon.ApiResponses;
using InfoSoftModel;

namespace InfoSoftAbstraction.IRepository
{
    public interface IActiveDeactiveRepository
    {
        Task<ApiResponse<bool>> DeleteById(ActiveDeactiveModel status);

    }
}
