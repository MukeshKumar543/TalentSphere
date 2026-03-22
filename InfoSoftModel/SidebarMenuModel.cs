namespace InfoSoftModel
{
    public class SidebarMenuModel
    {
        public int Id { get; set; }
        public string MenuName { get; set; }
        public string DisplayName { get; set; }
        public int DisplayOrder { get; set; }
        public int IsActive {  get; set; }
        public int IsDeleted {  get; set; }
        public int CreatedBy {  get; set; }
        public string CreatedOn { get; set; }
        public int UpdatedBy {  get; set; }
        public string UpdatedOn {  get; set; }
        
    }
}
