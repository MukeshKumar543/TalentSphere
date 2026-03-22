using System.Net;
using InfoSoftAbstraction.IRepository;
using InfoSoftAbstraction.IService;
using InfoSoftCommon.ApiResponses;
using InfoSoftModel;
using InfoSoftRepository;
namespace InfoSoftService
{
    public class ActiveDeactiveService : IActiveDeactiveService
    {
        private readonly IActiveDeactiveRepository _activedeactiveRepository;
        public ActiveDeactiveService(IActiveDeactiveRepository activedeactiveRepository)
        {
            this._activedeactiveRepository = activedeactiveRepository;
        }
       
        public async Task<ApiResponse<bool>> DeleteById(ActiveDeactiveModel status)
        {
            return await _activedeactiveRepository.DeleteById(status);
        }
    }
}
