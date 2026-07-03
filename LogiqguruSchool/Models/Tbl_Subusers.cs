using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LogiqguruSchool.Models
{
    public class Tbl_Subusers
    {
        public long SubUserId { get; set; }
        public long UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int ClassId { get; set; }
        public string ChildImage { get; set; }
        public string City { get; set; }
        public string School { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<int> Marksgainedinpretest { get; set; }
        public Nullable<int> Marksgainedincurriculumpretest { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<long> SectionId { get; set; }
    }
}