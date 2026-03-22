using InfoSoftModel;
using InfoSoftCommon.ApiResponses;
using InfoSoftAbstraction.IService;
using InfoSoftAbstraction.IRepository;

namespace InfoSoftService

{
    public class SidebarMenuService : ISidebarMenuService
    {
        private readonly ISidebarMenuRepository _sidebarmenuRepository;
        public SidebarMenuService(ISidebarMenuRepository sidebarmenuRepository)
        {
            this._sidebarmenuRepository = sidebarmenuRepository;
        }
        public async Task<List<SidebarMenuModel>> GetSidebar()
        {
            return await _sidebarmenuRepository.GetSidebar();
        }

        public async Task<int> AddSidebarMenu(SidebarMenuModel sidebarmenu)
        {
            return await _sidebarmenuRepository.AddSidebarMenu(sidebarmenu);
        }

        public async Task<SidebarMenuModel> GetSidebarMenuById(int Id)
        {
            return await _sidebarmenuRepository.GetSidebarMenuById(Id);
        }

        //public async Task<Employee> DeleteById(int id)
        //{
        //    return await _employeeRepository.DeleteById(id);
        //}
    }
}
