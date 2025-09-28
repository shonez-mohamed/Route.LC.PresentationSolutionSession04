using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Route.LC.DataAccess.Models
{
    public class BaseEntity // Include the common properties [Parent]
    {
        public int Id { get; set; }
        public int CreatedBy { get; set; } // UserId
        public DateTime? CreatedOn { get; set; } // the date time of creating the record
        public int ModifiedBy { get; set; } //UserId
        public DateTime? ModifiedOn { get; set; } // the date time of modifing the record
        public bool IsDeleted { get; set; } // Soft Delete
    }
}
