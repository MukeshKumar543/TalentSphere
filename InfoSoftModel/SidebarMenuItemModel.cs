namespace InfoSoftModel
{
    public class SidebarMenuItemModel
    {
        public int Id { get; set; }
        public string MenuName { get; set; }
        public string DisplayName { get; set; }
        public string ControllerName { get; set; }
        public string ActionName { get; set; }
        public int DisplayOrder { get; set; }
        public int? ParentId { get; set; }
        public int? IsActive {  get; set; }
        public int? IsDeleted {  get; set; }
        public int CreatedBy {  get; set; }
        public string? CreatedOn { get; set; }
        public int? UpdatedBy {  get; set; }
        public string? UpdatedOn {  get; set; }
        public int RoleId { get; set; }
        public int MenuId { get; set; }
        public List<SidebarMenuItemModel> Children { get; set; } = new List<SidebarMenuItemModel>();

    }
    public class PermissionRequest
    {
        public int? Id { get; set; }
        public List<int> MenuIds { get; set; }
        public int RoleId { get; set; }
        public int CreatedBy { get; set; }
    }

    public class ActiveDeactiveModel
    {
        public int id { get; set; }
        public bool isActive { get; set; }
        public string TableName { get; set; }
    }
}
