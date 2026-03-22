using InfoSoftCommon.ApiResponses;
using InfoSoftModel;

namespace InfoSoftAbstraction.IRepository
{
    public interface ISidebarMenuItemRepository
    {
        Task<List<SidebarMenuItemModel>> GetSidebar();
        Task<List<SidebarMenuItemModel>> GetSidebarByRoleAsync(int RoleId);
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
