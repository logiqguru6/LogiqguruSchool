using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LogiqguruSchoolApi.Models
{
    public class Sections
    {
        public string ClassName { get; set; }

        public long SECTION_ID { get; set; }
        public string SECTION_NAME { get; set; }

        public long CLASSID { get; set; }
        public long? Teacher_Id { get; set; }

    }
    public class Classwithsections : TBL_M_CLASS
    {
        public string Sections { get; set; }
    }
    public class Classdata
    {
        public long SECTION_ID { get; set; }

        public string ClassName { get; set; }

        public string SECTION_NAME { get; set; }

        public int TotalAssignedUsers { get; set; }

        public int TotalUnAssignedUsers { get; set; }
    }
}