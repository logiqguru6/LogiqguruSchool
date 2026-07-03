using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LogiqguruSchool.Models
{
    public class Classdashboard
    {
        public int Totalstudents { get; set; }

        public int Completeddrills { get; set; }
        public int Pendingdrills { get; set; }
    }
}