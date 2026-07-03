using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LogiqguruSchool.Models
{
    public class Studentsdatafromsectionid
    {
        public string UserName { get; set; }
        public long SubUserId { get; set; }
        public string FirstName { get; set; }
        public int TotalWorksheets { get; set; }
        public int Completed { get; set; }

        public int Pending { get; set; }

    }
    public class Classdata
    {
        public int SECTION_ID { get; set; }

        public string ClassName { get; set; }

        public string SECTION_NAME { get; set; }

        public int TotalAssignedUsers { get; set; }

        public int TotalUnAssignedUsers { get; set; }
    }
}