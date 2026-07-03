using LogiqguruSchoolApi.Models;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Configuration;
using System.Web.Http;

namespace LogiqguruSchoolApi.Controllers
{
    public class BaseController : ApiController
    {
        public bool InsertSchooldata(TBL_M_SCHOOLDATA data)
        {
            try
            {
                using (db_Entities context = new db_Entities())
                {
                    data.School_Id = GenerateRandomNo().ToString();
                    data.CreatedOn = DateTime.Now;
                    data.IsActive = true;
                    context.TBL_M_SCHOOLDATA.Add(data);
                    context.SaveChanges();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        public bool UpdateSchooldata(TBL_M_SCHOOLDATA data)
        {
            try
            {
                using (db_Entities context = new db_Entities())
                {
                    TBL_M_SCHOOLDATA update = context.TBL_M_SCHOOLDATA.Where(x => x.Id == data.Id).FirstOrDefault();
                    update.Address = data.Address;
                    update.City = data.City;
                    update.Country = data.Country;
                    update.Email = data.Email;
                    update.Incharge_Name = data.Incharge_Name;
                    update.Mobile = data.Mobile;
                    update.Password = data.Password;
                    update.Pincode = data.Pincode;
                    if (data.School_logo != null)
                        update.School_logo = data.School_logo;
                    update.School_name = data.School_name;
                    update.State = data.State;
                    update.UpdatedOn = DateTime.Now;
                    context.SaveChanges();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
        public bool UpdateSchooldata(int id)
        {
            try
            {
                using (db_Entities context = new db_Entities())
                {
                    TBL_M_SCHOOLDATA update = context.TBL_M_SCHOOLDATA.Where(x => x.Id == id).FirstOrDefault();
                    update.IsActive = false;
                    update.UpdatedOn = DateTime.Now;
                    context.SaveChanges();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
        public TBL_M_SCHOOLDATA GetfulldataSchool(long id)
        {
            using (db_Entities context = new db_Entities())
            {
                return context.TBL_M_SCHOOLDATA.Where(x => x.Id == id && x.IsActive == true).FirstOrDefault();
            }
        }
        public TBL_M_SCHOOLDATA GetfulldataSchool(string username, string password)
        {
            using (db_Entities context = new db_Entities())
            {
                var dataofschool = context.TBL_M_SCHOOLDATA.Where(x => x.School_Id == username && x.Password == password && x.IsActive == true).FirstOrDefault();
                return dataofschool;
            }
        }
        public Teacherwithschool GetfulldataTeacher(string username, string password)
        {
            using (db_Entities context = new db_Entities())
            {
                var dataofteacher = context.Database.SqlQuery<Teacherwithschool>("select t.*,s.School_logo as Schoollogo from TBL_M_TEACHERDATA t join TBL_M_SCHOOLDATA s on s.Id=t.Id where t.TeacheruniqueId=" + username+" and t.Password="+password).FirstOrDefault();
                //var dataofteacher = context.TBL_M_TEACHERDATA.Where(x => x.TeacheruniqueId == username && x.Password == password && x.IsActive == true).FirstOrDefault();
                return dataofteacher;
            }
        }
        protected DataTable GetProgramList(string username, string password)
        {
            DataTable dt = new DataTable();

            DataSet ds1 = new DataSet();
            using (SqlConnection cn = new SqlConnection(@"server=LAPTOP-K18DCAAK\SQLEXPRESS;Database=db_Logiqguruschool;Trusted_Connection=Yes;"))
            {
                using (SqlDataAdapter da = new SqlDataAdapter(@"select * from TBL_M_SCHOOLDATA where School_Id = '" + username + "' and Password='" + password + "'", cn))
                {
                    da.Fill(ds1, "TableName1");
                    if (da != null && ds1.Tables.Count > 0)
                    {
                        dt = ds1.Tables[0];
                    }
                }

            }

            return dt;
        }
        public List<TBL_M_SCHOOLDATA> GetfulldataSchool()
        {
            using (db_Entities context = new db_Entities())
            {
                return context.TBL_M_SCHOOLDATA.Where(x => x.IsActive == true).ToList();
            }
        }
        #region 

        public bool InsertTeacherdata(TBL_M_TEACHERDATA data, string[] section)
        {
            try
            {
                using (db_Entities context = new db_Entities())
                {
                    if (context.TBL_M_TEACHERDATA.Where(x => x.TeacheruniqueId == data.TeacheruniqueId).FirstOrDefault() == null)
                    {
                        data.Creadteddate = DateTime.Now;
                        data.IsActive = true;
                        data.TeacheruniqueId = GenerateRandomNo().ToString();
                        context.TBL_M_TEACHERDATA.Add(data);
                        context.SaveChanges();
                        foreach (var item in section)
                        {
                            long sectionid = Convert.ToInt64(item);
                            TBL_M_SECTIONS datatoupdate = context.TBL_M_SECTIONS.Where(x => x.SECTION_ID == sectionid).FirstOrDefault();
                            datatoupdate.Teacher_Id = data.Teacher_Id;
                            datatoupdate.UPDATEDDATE = DateTime.Now;
                            context.SaveChanges();
                        }
                        return true;
                    }
                    return false;
                }
            }
            catch
            {
                return false;
            }
        }
        public bool Updateteacherata(TBL_M_TEACHERDATA data, string[] section)
        {
            try
            {
                using (db_Entities context = new db_Entities())
                {
                    TBL_M_TEACHERDATA update = context.TBL_M_TEACHERDATA.Where(x => x.Teacher_Id == data.Teacher_Id).FirstOrDefault();
                    update.EmailId = data.EmailId;
                    update.Mobile = data.Mobile;
                    update.Password = data.Password;
                    update.TeacherName = data.TeacherName;
                    update.UpdatedDate = DateTime.Now;
                    context.SaveChanges();
                    List<TBL_M_SECTIONS> deleteold = context.TBL_M_SECTIONS.Where(x => x.Teacher_Id == data.Teacher_Id).ToList();
                    foreach (var item in deleteold)
                    {
                        item.Teacher_Id = 0;
                    }
                    context.SaveChanges();

                    foreach (var item in section)
                    {
                        long sectionid = Convert.ToInt64(item);

                        context.SaveChanges();
                        TBL_M_SECTIONS datatoupdate = context.TBL_M_SECTIONS.Where(x => x.SECTION_ID == sectionid).FirstOrDefault();
                        datatoupdate.Teacher_Id = update.Teacher_Id;
                        datatoupdate.UPDATEDDATE = DateTime.Now;
                        context.SaveChanges();
                    }
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        public List<TBL_M_TEACHERDATA> Getteacherlist(int schoolid)
        {
            using (db_Entities context = new db_Entities())
            {
                return context.TBL_M_TEACHERDATA.Where(x => x.IsActive == true&&x.Id== schoolid).ToList();
            }
        }
        public TBL_M_TEACHERDATA Getteacherbyid(int id)
        {
            using (db_Entities context = new db_Entities())
            {
                return context.TBL_M_TEACHERDATA.Where(x => x.IsActive == true && x.Teacher_Id == id).FirstOrDefault();
            }
        }

        #endregion
        #region
        #endregion
        public List<Classwithsections> Getclasslist(long schoolid)
        {
            using (db_Entities context = new db_Entities())
            {
                return context.Database.SqlQuery<Classwithsections>("SELECT c.*, STUFF((SELECT ', ' + CAST(SECTION_NAME AS VARCHAR(10))[text()]         FROM TBL_M_SECTIONS         WHERE ClassId = c.ClassId  and School_Id="+schoolid+"       FOR XML PATH(''), TYPE)        .value('.', 'NVARCHAR(MAX)'), 1, 2, ' ') Sections FROM[db_Logiqguruschool].[dbo].[TBL_M_CLASS] c").ToList();
            }
        }
        public bool Insersections(string[] sections, int ClassId, long schoolid)
        {
            try
            {
                using (db_Entities context = new db_Entities())
                {

                    List<string> dataofsections = context.TBL_M_SECTIONS.Where(x => x.CLASSID == ClassId && x.School_Id == schoolid).Select(x => x.SECTION_NAME).ToList();
                    foreach (string x in sections)
                    {
                        if (dataofsections.Contains(x))
                        {

                        }
                        else
                        {
                            TBL_M_SECTIONS datatoinsert = new TBL_M_SECTIONS();
                            datatoinsert.SECTION_NAME = x;
                            datatoinsert.CLASSID = ClassId;
                            datatoinsert.CREATEDATE = DateTime.Now;
                            datatoinsert.IS_ACTIVE = true;
                            datatoinsert.School_Id = schoolid;
                            datatoinsert.Teacher_Id = 0;
                            context.TBL_M_SECTIONS.Add(datatoinsert);
                            context.SaveChanges();
                        }
                    }
                    return true;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public bool Updatesections(List<TBL_M_SECTIONS> sections, int ClassId, long schoolid)
        {
            try
            {
                using (db_Entities context = new db_Entities())
                {
                    foreach (var item in sections)
                    {
                        if (item.SECTION_ID != 0)
                        {
                            TBL_M_SECTIONS datatoupdate = context.TBL_M_SECTIONS.Where(x => x.SECTION_ID == item.SECTION_ID).FirstOrDefault();
                            datatoupdate.SECTION_NAME = item.SECTION_NAME;
                            datatoupdate.UPDATEDDATE = DateTime.Now;
                            context.SaveChanges();
                        }
                        else
                        {
                            string[] arrTeamMembers = new string[] { item.SECTION_NAME };
                            Insersections(arrTeamMembers, ClassId, schoolid);
                        }
                    }
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
        public List<TBL_M_SECTIONS> Getsectionsdata(int? classid, int? schoolid)
        {
            using (db_Entities context = new db_Entities())
            {
                return context.TBL_M_SECTIONS.Where(x => x.IS_ACTIVE == true && x.School_Id == schoolid && x.CLASSID == classid).ToList();
            }
        }
        public List<Sections> Getsectionsdata(int? schoolid)
        {
            using (db_Entities context = new db_Entities())
            {
                return context.Database.SqlQuery<Sections>("select * from [dbo].[Sections] where School_Id="+schoolid+ " and Teacher_Id=0 order by classname").ToList();
            }
        }
        public List<Sections> Getsectionsdatabasedonteacherid(int? teacherid,int schoolid)
        {
            using (db_Entities context = new db_Entities())
            {
                return context.Database.SqlQuery<Sections>("select s.SECTION_ID,s.SECTION_NAME,s.CLASSID,c.ClassName,t.Teacher_Id from  TBL_M_SECTIONS s left join TBL_M_TEACHERDATA t on t.Teacher_Id=s.Teacher_Id and t.Teacher_Id=" + teacherid + " join TBL_M_CLASS c on c.ClassId = s.CLASSID where s.school_id="+schoolid+ " and  (s.Teacher_Id=" + teacherid+" or s.Teacher_Id=0)").ToList();
            }
        }
        public List<Sections> Getsectionsdatabasedonteacherid(int? teacherid)
        {
            using (db_Entities context = new db_Entities())
            {
                return context.Database.SqlQuery<Sections>("select s.SECTION_ID,s.SECTION_NAME,s.CLASSID,c.ClassName,t.Teacher_Id from  TBL_M_SECTIONS s  join TBL_M_TEACHERDATA t on t.Teacher_Id=s.Teacher_Id and t.Teacher_Id="+teacherid+" join TBL_M_CLASS c on c.ClassId = s.CLASSID ").ToList();
            }
        }
        public bool Deleteteacher(int Teacherid)
        {
            try
            {
                using (db_Entities context = new db_Entities())
                {
                    TBL_M_TEACHERDATA update = context.TBL_M_TEACHERDATA.Where(x => x.Teacher_Id == Teacherid).FirstOrDefault();
                    update.IsActive = false;
                    context.SaveChanges();
                    List<TBL_M_SECTIONS> deleteold = context.TBL_M_SECTIONS.Where(x => x.Teacher_Id == Teacherid).ToList();
                    foreach (var item in deleteold)
                    {
                        item.Teacher_Id = 0;
                    }
                    context.SaveChanges();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
        public DataSet DataUploads(DataTable dtUsers, string filename, string path)
        {
            //string conString = @"Data Source=S148-66-128-33\HUWSQLEXPRESS;Initial Catalog=db_Logiqguruschool;User ID=sa;Password=Sonalzon; Connect Timeout=1000;";
            //string conString = @"Data Source=LAPTOP-K18DCAAK\SQLEXPRESS;Initial Catalog=db_Logiqguruschool;User ID=sa;Password=Zon@123; Connect Timeout=1000;";

            string conString = WebConfigurationManager.AppSettings["constr"];

            string cmd = "SP_M_WEB_API_USERS_IMPORT";
            SqlParameter[] commandparameters =
            {
                new SqlParameter("@FileName",SqlDbType.NVarChar,20),
                new SqlParameter("@FilePath",SqlDbType.NVarChar,100),
                new SqlParameter("@RowsCount",SqlDbType.Int),
                new SqlParameter("@UDT_USERS",SqlDbType.Structured)
            };
            commandparameters[0].Value = filename;
            commandparameters[1].Value = path;
            commandparameters[2].Value = dtUsers.Rows.Count;
            commandparameters[3].Value = dtUsers;
            return SqlHelper.ExecuteDataset(conString, CommandType.StoredProcedure, cmd, commandparameters);
        }
        public List<Tbl_M_UserInfo> Getallstudents()
        {
            using (db_Entities context = new db_Entities())
            {
                return context.Tbl_M_UserInfo.Where(x => x.IsAssignedtoLogiq == false).ToList();
            }
        }
        public List<Tbl_M_UserInfo> Getassignedstudentslist(int Id)
        {
            using (db_Entities context = new db_Entities())
            {
                string sch = Id.ToString();
                return context.Tbl_M_UserInfo.Where(x => x.IsAssignedtoLogiq == true&&x.SchoolId== sch).ToList();
            }
        }
        public bool updatetoassigned(List<Tbl_M_UserInfo> userdata)
        {
            try
            {
                using (db_Entities context = new db_Entities())
                {
                    foreach (var item in userdata)
                    {
                        Tbl_M_UserInfo datatoupdate = context.Tbl_M_UserInfo.Where(x => x.Id == item.Id).FirstOrDefault();
                        datatoupdate.IsAssignedtoLogiq = true;
                        context.SaveChanges();
                    }
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        public List<Filedata> Getfiledata(int schoolid)
        {
            using (db_Entities context = new db_Entities())
            {
                return context.Database.SqlQuery<Filedata>("select f.File_ID,f.File_Name,count(u.Id) as Success,count(eu.Id) as Failure from TBL_M_FILE_INFO f left join Tbl_M_UserInfo u on u.Fileid = f.File_ID left join[dbo].[TBL_E_Errorusers] eu on eu.Fileid = f.File_ID where u.SchoolId="+schoolid+ " group by f.File_ID, f.File_Name order by f.File_ID desc").ToList();
            }
        }
        public List<Schoolwithunassignedcount> GetSchoolwithunassignedcounts()
        {
            using (db_Entities context = new db_Entities())
            {
                return context.Database.SqlQuery<Schoolwithunassignedcount>("exec [SP_M_WEB_API_Schoollist]").ToList();
            }
        }
        public int GenerateRandomNo()
        {
            int _min = 100000;
            int _max = 999999;
            Random _rdm = new Random();
            return _rdm.Next(_min, _max);
        }
        public void ExceptionLog(string method, string desc, Exception ex)
        {
            using (db_Entities context = new db_Entities())
            {
                TBL_M_EXCEPTIONS objExceptionLog = new TBL_M_EXCEPTIONS();
                objExceptionLog.APP_NAME = "Logiq";
                objExceptionLog.METHOD_NAME = method;
                objExceptionLog.MESSAGE = ex.Message;
                objExceptionLog.DESCRIPTION = desc;
                if (ex.InnerException != null)
                    objExceptionLog.INNER_EXCEPTION = ex.InnerException.ToString();
                else
                    objExceptionLog.INNER_EXCEPTION = " ";
                objExceptionLog.EXCEPTION_DATE = DateTime.Now;
                context.TBL_M_EXCEPTIONS.Add(objExceptionLog);
                context.SaveChanges();
            }
        }
        public List<Classdata> Classeslist(int schoolid)
        {
            using (db_Entities context = new db_Entities())
            {
                var sectionids = new SqlParameter("@Schoolid", schoolid);

                return context.Database.SqlQuery<Classdata>("exec [Sp_Classeslist] @Schoolid" ,sectionids).ToList();
            }
        }
        public List<Tbl_M_UserInfo> Userdata(int sectionid)
        {
            using (db_Entities context = new db_Entities())
            {
                string sec = sectionid.ToString();
                return context.Tbl_M_UserInfo.Where(x => x.IsAssignedtoLogiq == false && x.SectionId == sec).ToList();
            }
        }
        public Schooldashboard Getschooldashboard(int schoolid)
        {
            using (db_Entities context = new db_Entities())
            {
                var schoolids = new SqlParameter("@Schoolid", schoolid);

                return context.Database.SqlQuery<Schooldashboard>("exec [GETSCHOOLDASHBOARD] @Schoolid", schoolids).FirstOrDefault();
            }
        }
        public bool Updateteacherpassword(string password, int Id)
        {
            try
            {
                using (db_Entities context = new db_Entities())
                {
                    TBL_M_TEACHERDATA update = context.TBL_M_TEACHERDATA.Where(x => x.Teacher_Id == Id).FirstOrDefault();
                    update.Password = password;
                    context.SaveChanges();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
        public bool Updateschoolpassword(string password, int Id)
        {
            try
            {
                using (db_Entities context = new db_Entities())
                {
                    TBL_M_SCHOOLDATA update = context.TBL_M_SCHOOLDATA.Where(x => x.Id == Id).FirstOrDefault();
                    update.Password = password;
                    context.SaveChanges();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}