using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LogiqguruSchool.Models
{
    public class TBL_M_SCHOOLDATA
    {
        public long Id { get; set; }
        public string School_Id { get; set; }
        public string School_name { get; set; }
        public string Address { get; set; }
        public string Incharge_Name { get; set; }
        public string Mobile { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string School_logo { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public System.DateTime CreatedOn { get; set; }
        public Nullable<System.DateTime> UpdatedOn { get; set; }
        public string Country { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Pincode { get; set; }
    }
    public class Tbl_M_UserInfo
    {
        public long Id { get; set; }
        public string UserName { get; set; }
        public string Mobile { get; set; }
        public string StateName { get; set; }
        public string Country { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int ClassId { get; set; }
        public string City { get; set; }
        public string School { get; set; }
        public bool IsAssignedtoLogiq { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<System.DateTime> AssignedOn { get; set; }
        public string SchoolId { get; set; }
        public string SectionId { get; set; }
    }
}