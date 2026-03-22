using InfoSoftCommon.ApiResponses;
using InfoSoftModel;

namespace InfoSoftAbstraction.IService
{
    public interface ISidebarMenuItemService
    {
        Task<ApiResponse<List<SidebarMenuItemModel>>> GetSidebar();
        Task<ApiResponse<List<SidebarMenuItemModel>>> GetSidebarByRoleAsync(int RoleId);
        Task<List<SidebarMenuItemModel>> MenuDropdown();
        
        Task<ApiResponse<int>> AddSidebarMenuItem(SidebarMenuItemModel sidebarmenuitem);
        Task<SidebarMenuItemModel> GetSidebarMenuItemById(int Id);
        Task<List<SidebarMenuItemModel>> GetMenudata();
        Task<ApiResponse<int>> SubmitPermission(PermissionRequest request);
        Task<int> AssignRole(RolesModel roles);
        Task<List<LogInModel>> GetAllUsers();
        Task<ApiResponse<bool>> DeleteById(ActiveDeactiveModel status);

    }
}
