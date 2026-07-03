using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LogiqguruSchool.Models
{
    public class Tbl_Curriculamworksheets
    {
        public long Curriculamid { get; set; }
        public long SubUserId { get; set; }
        public long ChapterId { get; set; }
        public bool IsVideoopened { get; set; }

        public bool? IsCompleted { get; set; }

        public int Examtype { get; set; }
        public Nullable<bool> Isopened { get; set; }
        public Nullable<System.DateTime> Openeddate { get; set; }
        public Nullable<System.DateTime> Accessgranteddate
        {
            get; set;
        }
        public string Videolink { get; set; }
        public string Pdflink { get; set; }
        public string Videoname { get; set; }
        public string Pdfname { get; set; }

        public string Filepath { get; set; }
        public string Name { get; set; }

        public Nullable<bool> Tobeopened { get; set; }
        public Nullable<int> Status { get; set; }
        public Nullable<System.DateTime> Completeddate { get; set; }
        public Nullable<bool> IsPuzzlePDFOpenened { get; set; }
        public Nullable<long> PuzzleId { get; set; }

        public Nullable<System.DateTime> Expirydate { get; set; }

    }
}