using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfoSoftModel
{
    public class CountryModel
    {
        public int Id { get; set; }
        public string CountryName { get; set; }
        public int? IsActive { get; set; }
        public int? IsDeleted { get; set; }
        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public string? CreatedOn { get; set; }
        public string? UpdatedOn { get; set; }
    }
}
