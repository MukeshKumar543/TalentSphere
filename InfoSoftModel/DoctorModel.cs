using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfoSoftModel
{
    public class DoctorModel
    {
        public int TenantId { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string DoctorCode { get; set; }

        public int GenderId { get; set; }

        public DateTime DOB { get; set; }

        public string PhoneNumber { get; set; }

        public string Email { get; set; }

        public string Address { get; set; }

       // public int SpecializationId { get; set; }

        public string Qualification { get; set; }

        public int ExperienceYears { get; set; }

        public string RegistrationNumber { get; set; }

        public decimal ConsultationFee { get; set; }

        public string Bio { get; set; }

        public string ProfileImageUrl { get; set; }

        public int IsActive { get; set; }

        public int IsDeleted { get; set; }

       // public int CreatedBy { get; set; }

       // public DateTime CreatedOn { get; set; }

      //  public int? UpdatedBy { get; set; }

      //  public DateTime? UpdatedOn { get; set; }
    }
}
