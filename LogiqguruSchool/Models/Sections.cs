using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LogiqguruSchool.Models
{
    public class Sections
    {
        public string ClassName { get; set; }

        public long SECTION_ID { get; set; }
        public string SECTION_NAME { get; set; }

        public long CLASSID { get; set; }
        public long? Teacher_Id { get; set; }

    }

}