using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfoSoftModel
{
    public class GuestPageModel
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Address { get; set; }
        public decimal Amount { get; set; }
        public int? GuestType { get; set; }
        public int? IsActive { get; set; }
        public int? IsDeleted { get; set; }
        public int? UserId { get; set; }
        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public string? CreatedOn { get; set; }
        public string? UpdatedOn { get; set; }
    }
}
