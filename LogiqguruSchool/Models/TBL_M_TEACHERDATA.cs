using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LogiqguruSchool.Models
{
    public class TBL_M_TEACHERDATA
    {
        public long Teacher_Id { get; set; }
        public long Id { get; set; }
        public string TeacheruniqueId { get; set; }
        public string TeacherName { get; set; }
        public string EmailId { get; set; }
        public string Password { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public System.DateTime Creadteddate { get; set; }
        public Nullable<System.DateTime> UpdatedDate { get; set; }
        public string Mobile { get; set; }

    }
}