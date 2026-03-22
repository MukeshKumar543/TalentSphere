using InfoSoftModel;

namespace InfoSoftAbstraction.IService
{
    public interface ISidebarMenuService
    {
        Task<List<SidebarMenuModel>> GetSidebar();
        
        Task<int> AddSidebarMenu(SidebarMenuModel sidebarmenu);
        Task<SidebarMenuModel> GetSidebarMenuById(int Id);
     
       
    }
}
