using InfoSoftModel;

namespace InfoSoftAbstraction.IRepository
{
    public interface ISidebarMenuRepository
    {
        Task<List<SidebarMenuModel>> GetSidebar();
        Task<int> AddSidebarMenu(SidebarMenuModel sidebarmenu);
        Task<SidebarMenuModel> GetSidebarMenuById(int Id);
        //Task<Employee> DeleteById(int Id);
        
    }
}
