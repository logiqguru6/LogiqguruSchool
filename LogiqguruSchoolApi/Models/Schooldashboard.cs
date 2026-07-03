using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LogiqguruSchoolApi.Models
{
    public class Schooldashboard
    {
        public int TotalSections { get; set; }

        public int TotalTeachers { get; set; }

        public int TotalAssignedStudents { get; set; }
    }
}