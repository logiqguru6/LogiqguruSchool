using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LogiqguruSchoolApi.Models
{
    public class Filedata
    {
        public int File_ID { get; set; }

        public string File_Name { get; set; }

        public int Success { get; set; }
        public int Failure { get; set; }
    }
}