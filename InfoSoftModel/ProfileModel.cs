using Microsoft.AspNetCore.Http;

namespace InfoSoftModel
{
    public class ProfileModel
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNo { get; set; }
        public IFormFile ProfileImage { get; set; }
        public string? ProfileImagePath { get; set; }
        public string UserEmail { get; set; }
        public string Password { get; set; }
        public bool IsAdmin { get; set; }
        public int IsActive { get; set; }
        public int IsDeleted { get; set; }
        public int CreatedBy { get; set; }
        public string CreatedDate { get; set; }
        public int UpdatedBy { get; set; }
        public string UpdatedOn { get; set; }
        
    }
}
