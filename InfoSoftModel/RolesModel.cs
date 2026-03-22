namespace InfoSoftModel
{
    public class RolesModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        
        public int IsActive { get; set; }
        public int IsDeleted { get; set; }
        public int CreatedBy { get; set; }
        public string CreatedOn { get; set; }
        public int UpdatedBy { get; set; }
        public string UpdatedOn { get; set; }
            public List<string> SelectedRoles { get; set; } = new List<string>();
    }
}
