using System.Net;
using InfoSoftAbstraction.IRepository;
using InfoSoftAbstraction.IService;
using InfoSoftCommon.ApiResponses;
using InfoSoftModel;
using InfoSoftRepository;
namespace InfoSoftService
{
    public class SidebarMenuItemService : ISidebarMenuItemService
    {
        private readonly ISidebarMenuItemRepository _sidebarmenuitemRepository;
        public SidebarMenuItemService(ISidebarMenuItemRepository sidebarmenuitemRepository)
        {
            this._sidebarmenuitemRepository = sidebarmenuitemRepository;
        }
        public async Task<ApiResponse<List<SidebarMenuItemModel>>> GetSidebar()
        {
            var sidebar =  await _sidebarmenuitemRepository.GetSidebar();
            return new ApiResponse<List<SidebarMenuItemModel>>
            {
                ResponseCode = HttpStatusCode.OK,
                Success = true,
                Data = sidebar,
                Message = "SidebarMenu list fetched successfully",
                TotalCount = sidebar.Count
            };
        } 
        public async Task<List<SidebarMenuItemModel>> MenuDropdown()
        {
            return await _sidebarmenuitemRepository.MenuDropdown();
        }

        public async Task<ApiResponse<int>> AddSidebarMenuItem(SidebarMenuItemModel sidebarmenuitem)
        {
            return await _sidebarmenuitemRepository.AddSidebarMenuItem(sidebarmenuitem);
        }

        public async Task<SidebarMenuItemModel> GetSidebarMenuItemById(int Id)
        {
            return await _sidebarmenuitemRepository.GetSidebarMenuItemById(Id);
        }
        public async Task<ApiResponse<List<SidebarMenuItemModel>>> GetSidebarByRoleAsync(int RoleId)
        {
            var sidebar = await _sidebarmenuitemRepository.GetSidebarByRoleAsync(RoleId);

            return new ApiResponse<List<SidebarMenuItemModel>>
            {
                ResponseCode = HttpStatusCode.OK,
                Success = true,
                Data = sidebar,
                Message = "SidebarMenu list fetched successfully",
                TotalCount = sidebar.Count
            };
        }


        public async Task<List<SidebarMenuItemModel>> GetMenudata()
        {
            return await _sidebarmenuitemRepository.GetMenudata();
        }
        public async Task<ApiResponse<int>> SubmitPermission(PermissionRequest request)
        {
            return await _sidebarmenuitemRepository.SubmitPermission(request);
        }
        public async Task<int> AssignRole(RolesModel roles)
        {
            return await _sidebarmenuitemRepository.AssignRole(roles);
        }

        public async Task<List<LogInModel>> GetAllUsers()
        {
            return await _sidebarmenuitemRepository.GetAllUsers();
        }
        public async Task<ApiResponse<bool>> DeleteById(ActiveDeactiveModel status)
        {
            return await _sidebarmenuitemRepository.DeleteById(status);
        }
    }
}
