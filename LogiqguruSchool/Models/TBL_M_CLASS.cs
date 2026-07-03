using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LogiqguruSchool.Models
{
    public class TBL_M_CLASS
    {
        public long ClassId { get; set; }
        public string ClassName { get; set; }
        public System.DateTime CreatedOn { get; set; }
        public bool Status { get; set; }
    }
}