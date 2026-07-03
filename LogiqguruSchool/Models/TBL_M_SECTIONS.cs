using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LogiqguruSchool.Models
{
    public class TBL_M_SECTIONS
    {
        public long SECTION_ID { get; set; }
        public long CLASSID { get; set; }
        public string SECTION_NAME { get; set; }
        public bool IS_ACTIVE { get; set; }
        public Nullable<System.DateTime> CREATEDATE { get; set; }
        public Nullable<System.DateTime> UPDATEDDATE { get; set; }
        public long Teacher_Id { get; set; }
        public Nullable<long> School_Id { get; set; }
    }
}