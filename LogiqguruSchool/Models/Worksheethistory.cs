using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LogiqguruSchool.Models
{
    public class Worksheethistory
    {
        public long WorksheetId { get; set; }

        public string Completeddate { get; set; }

        public string Chaptername { get; set; }

        public int Marksgainedinthissheet { get; set; }

        public int Accuracy { get; set; }

        public string Coins { get; set; }
        public Nullable<bool> IsAssessment { get; set; }
        public int Examtype { get; set; }
    }
}