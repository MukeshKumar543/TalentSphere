using System.Net;
using InfoSoftCommon.ApiResponses;
using InfoSoftAbstraction.IRepository;
using InfoSoftAbstraction.IService;
using InfoSoftModel;


namespace InfoSoftService
{
    public class RoleService : IRoleService
    {
        private readonly IRoleRepository _roleRepository;
        public RoleService(IRoleRepository roleRepository)
        {
            _roleRepository = roleRepository;
        }
        public async Task<ApiResponse<List<RoleModel>>> GetRole()
        {
            var role = await _roleRepository.GetRole();
            return new ApiResponse<List<RoleModel>>
            {
                ResponseCode = HttpStatusCode.OK,
                Success = true,
                Data = role,
                Message = "Role list fetched successfully",
                TotalCount = role.Count
            };
        }

        public async Task<ApiResponse<int>> AddRole(RoleModel role)
        {
            return await _roleRepository.AddRole(role);
        }

        public async Task<List<RoleModel>> GetUsersByRole(int RoleId)
        {
            return await _roleRepository.GetUsersByRole(RoleId);
        }

        public async Task<RoleModel> GetRoleById(int Id)
        {
            return await _roleRepository.GetRoleById(Id);
        }
        public async Task<ApiResponse<int>> AssignRoles(RolesModel roles)
        {
            return  await _roleRepository.AssignRoles(roles);
          
        }
    }
}
