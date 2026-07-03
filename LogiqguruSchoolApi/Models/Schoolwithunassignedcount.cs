using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LogiqguruSchoolApi.Models
{
    public class Schoolwithunassignedcount:TBL_M_SCHOOLDATA
    {
        public int? Numberofunassigned { get; set; }
        public int? Numberofassigned { get; set; }

    }
}