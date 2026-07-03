using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LogiqguruSchool.Models
{
    public class Chapterdata
    {
        public int ChapterId { get; set; }
        public string Chaptername { get; set; }
        public Nullable<bool> IsAssessment { get; set; }
    }
}