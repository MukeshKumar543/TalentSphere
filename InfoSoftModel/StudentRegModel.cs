using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfoSoftModel
{
    public class StudentRegModel
    {
        public int StudentId { get; set; }
        public int RollNo { get; set; }
        public string FullName { get; set; }
        public string FatherName { get; set; }
        public string DateBirth { get; set; }
        public string MobileNo { get; set; }
        public string EmailId { get; set; }
        public string Gender { get; set; }
        public string Department { get; set; }
        public string Course { get; set; }
        public string City { get; set; }
        public string Address { get; set; }
        public IFormFile Profilepicture { get; set; }
        public string? ProfilepicturePath { get; set; }
        public int? IsActive { get; set; }
        public int? IsDeleted { get; set; }
        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
    }
}

 