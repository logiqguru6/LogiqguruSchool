using ExcelDataReader;
using LogiqguruSchoolApi.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Web.Configuration;
using System.Web.Http;
using VMD.RESTApiResponseWrapper.Net.Wrappers;


namespace LogiqguruSchoolApi.Controllers
{
    public class SchoolApiController : BaseController
    {
        [HttpPost]
        [Route("api/School")]
        public APIResponse School([FromBody] TBL_M_SCHOOLDATA data)
        {
            bool status = InsertSchooldata(data);
            if (status)
                return new APIResponse(Convert.ToInt16(HttpStatusCode.OK), Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.OK), status);
            else
                throw new ApiException(Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.InternalServerError));
        }
        [HttpPut]
        [Route("api/School")]
        public APIResponse Schooledit([FromBody] TBL_M_SCHOOLDATA data)
        {
            bool status = UpdateSchooldata(data);

            if (status)
                return new APIResponse(Convert.ToInt16(HttpStatusCode.OK), Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.OK), status);
            else
                throw new ApiException(Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.InternalServerError));
        }
        [HttpGet]
        [Route("api/School")]
        public APIResponse School(long id)
        {
            TBL_M_SCHOOLDATA uws = GetfulldataSchool(id);
            //List<Tbl_Subusers> subusers = rep.Get(x => x.UserId == Userid).ToList();
            if (uws != null)
                return new APIResponse(Convert.ToInt16(HttpStatusCode.OK), Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.OK), uws);
            else if (uws == null)
                return new APIResponse(Convert.ToInt16(HttpStatusCode.NotFound), Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.NotFound), null);
            else
                throw new ApiException(Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.InternalServerError));

        }
        [HttpGet]
        [Route("api/SchoolList")]
        public APIResponse SchoolList()
        {
            List<Schoolwithunassignedcount> uws = GetSchoolwithunassignedcounts();
            //List<Tbl_Subusers> subusers = rep.Get(x => x.UserId == Userid).ToList();
            if (uws != null)
                return new APIResponse(Convert.ToInt16(HttpStatusCode.OK), Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.OK), uws);
            else if (uws == null)
                return new APIResponse(Convert.ToInt16(HttpStatusCode.NotFound), Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.NotFound), null);
            else
                throw new ApiException(Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.InternalServerError));
        }
        [HttpPut]
        [Route("api/DeleteSchool")]
        public APIResponse DeleteSchool([FromUri] int id)
        {
            bool status = UpdateSchooldata(id);
            if (status)
                return new APIResponse(Convert.ToInt16(HttpStatusCode.OK), Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.OK), status);
            else
                throw new ApiException(Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.InternalServerError));
        }
        [HttpGet]
        [Route("api/Login")]
        public APIResponse Logindata(string username, string password)
        {
            TBL_M_SCHOOLDATA uws = GetfulldataSchool(username, password);
            //List<Tbl_Subusers> subusers = rep.Get(x => x.UserId == Userid).ToList();
            if (uws != null)
                return new APIResponse(Convert.ToInt16(HttpStatusCode.OK), Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.OK), uws);
            else if (uws == null)
                return new APIResponse(Convert.ToInt16(HttpStatusCode.NotFound), Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.NotFound), null);
            else
                throw new ApiException(Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.InternalServerError));

        }
        [HttpGet]
        [Route("api/TeacherLogin")]
        public APIResponse TeacherLogindata(string username, string password)
        {
            Teacherwithschool uws = GetfulldataTeacher(username, password);
            //List<Tbl_Subusers> subusers = rep.Get(x => x.UserId == Userid).ToList();
            if (uws != null)
                return new APIResponse(Convert.ToInt16(HttpStatusCode.OK), Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.OK), uws);
            else if (uws == null)
                return new APIResponse(Convert.ToInt16(HttpStatusCode.NotFound), Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.NotFound), null);
            else
                throw new ApiException(Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.InternalServerError));

        }
        [HttpPost]
        [Route("api/Teacher")]
        public APIResponse Teacher([FromBody] TBL_M_TEACHERDATA data,[FromUri] string  sections)
        {
            string[] section = sections.Split(',');

            bool status = false;
            if (data.Teacher_Id != 0)
                status = Updateteacherata(data, section);
            else
                status = InsertTeacherdata(data, section);
            if (status)
                return new APIResponse(Convert.ToInt16(HttpStatusCode.OK), Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.OK), status);
            else
                throw new ApiException(Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.InternalServerError));
        }
        [HttpGet]
        [Route("api/TeacherList")]
        public APIResponse TeacherList(int schoolid)
        {
            List<TBL_M_TEACHERDATA> uws = Getteacherlist(schoolid);
            //List<Tbl_Subusers> subusers = rep.Get(x => x.UserId == Userid).ToList();
            if (uws != null)
                return new APIResponse(Convert.ToInt16(HttpStatusCode.OK), Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.OK), uws);
            else if (uws == null)
                return new APIResponse(Convert.ToInt16(HttpStatusCode.NotFound), Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.NotFound), null);
            else
                throw new ApiException(Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.InternalServerError));

        }
        [HttpGet]
        [Route("api/Teacherbyid")]
        public APIResponse Teacherbyid(int id)
        {
            TBL_M_TEACHERDATA uws = Getteacherbyid(id);
            //List<Tbl_Subusers> subusers = rep.Get(x => x.UserId == Userid).ToList();
            if (uws != null)
                return new APIResponse(Convert.ToInt16(HttpStatusCode.OK), Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.OK), uws);
            else if (uws == null)
                return new APIResponse(Convert.ToInt16(HttpStatusCode.NotFound), Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.NotFound), null);
            else
                throw new ApiException(Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.InternalServerError));

        }
        [HttpGet]
        [Route("api/Classlist")]
        public APIResponse Classlist(long schoolid)
        {
            List<Classwithsections> uws = Getclasslist(schoolid);
            //List<Tbl_Subusers> subusers = rep.Get(x => x.UserId == Userid).ToList();
            if (uws != null)
                return new APIResponse(Convert.ToInt16(HttpStatusCode.OK), Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.OK), uws);
            else if (uws == null)
                return new APIResponse(Convert.ToInt16(HttpStatusCode.NotFound), Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.NotFound), null);
            else
                throw new ApiException(Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.InternalServerError));

        }
        [HttpPost]
        [Route("api/Assignsections")]
        public APIResponse Assignsections([FromUri] string sections, int ClassId,long schoolid)
        {
            string[] section = sections.Split(',');
            bool status = Insersections(section, ClassId, schoolid);
            if (status)
                return new APIResponse(Convert.ToInt16(HttpStatusCode.OK), Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.OK), status);
            else
                throw new ApiException(Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.InternalServerError));
        }
        [HttpPost]
        [Route("api/EditAssignsections")]
        public APIResponse EditAssignsections([FromBody] List<TBL_M_SECTIONS> sections,[FromUri] int ClassId, [FromUri] long schoolid)
        {
            bool status = Updatesections(sections, ClassId, schoolid);
            if (status)
                return new APIResponse(Convert.ToInt16(HttpStatusCode.OK), Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.OK), status);
            else
                throw new ApiException(Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.InternalServerError));
        }
        

             [HttpGet]
        [Route("api/Getsections")]
        public APIResponse Getsections(int? classid, int? schoolid)
        {
            List<TBL_M_SECTIONS> uws = Getsectionsdata(classid, schoolid);
            //List<Tbl_Subusers> subusers = rep.Get(x => x.UserId == Userid).ToList();
            if (uws != null)
                return new APIResponse(Convert.ToInt16(HttpStatusCode.OK), Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.OK), uws);
            else if (uws == null)
                return new APIResponse(Convert.ToInt16(HttpStatusCode.NotFound), Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.NotFound), null);
            else
                throw new ApiException(Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.InternalServerError));

        }
        [HttpGet]
        [Route("api/Getsectionsdatabasedonteacherid")]
        public APIResponse Getsections(int? teacherid,int schoolid)
        {
            List<Sections> uws = Getsectionsdatabasedonteacherid(teacherid, schoolid);
            //List<sec> subusers = rep.Get(x => x.UserId == Userid).ToList();
            if (uws != null)
                return new APIResponse(Convert.ToInt16(HttpStatusCode.OK), Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.OK), uws);
            else if (uws == null)
                return new APIResponse(Convert.ToInt16(HttpStatusCode.NotFound), Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.NotFound), null);
            else
                throw new ApiException(Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.InternalServerError));

        }
        [HttpGet]
        [Route("api/Getsectionsdatabasedonteacher")]
        public APIResponse Getsections(int? teacherid)
        {
            List<Sections> uws = Getsectionsdatabasedonteacherid(teacherid);
            //List<sec> subusers = rep.Get(x => x.UserId == Userid).ToList();
            if (uws != null)
                return new APIResponse(Convert.ToInt16(HttpStatusCode.OK), Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.OK), uws);
            else if (uws == null)
                return new APIResponse(Convert.ToInt16(HttpStatusCode.NotFound), Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.NotFound), null);
            else
                throw new ApiException(Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.InternalServerError));

        }
        [HttpGet]
        [Route("api/GetAllSectionsofschool")]
        public APIResponse GetAllSectionsofschool( int? schoolid)
        {
            List<Sections> uws = Getsectionsdata( schoolid);
            //List<sec> subusers = rep.Get(x => x.UserId == Userid).ToList();
            if (uws != null)
                return new APIResponse(Convert.ToInt16(HttpStatusCode.OK), Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.OK), uws);
            else if (uws == null)
                return new APIResponse(Convert.ToInt16(HttpStatusCode.NotFound), Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.NotFound), null);
            else
                throw new ApiException(Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.InternalServerError));

        }
        [HttpPut]
        [Route("api/Deleteteacher")]
        public APIResponse DeleteTeacher([FromUri] int Teacherid)
        {
            bool status = Deleteteacher(Teacherid);

            if (status)
                return new APIResponse(Convert.ToInt16(HttpStatusCode.OK), Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.OK), status);
            else
                throw new ApiException(Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.InternalServerError));
        }
        [Route("api/Uploaddata")]
        [HttpPost]
        public APIResponse DataUpload([FromBody] clsfilePath file,[FromUri]int schoolid)
        {
            DataSet ds = new DataSet();
            DataTable dt = new DataTable();
            try
            {

                var path = file.filePath;
                var newpath = path.Replace("~", WebConfigurationManager.AppSettings["fileslocation"]);
                string filename = Path.GetFileName(newpath);
                DataTable dtUsers = new DataTable();
                dtUsers.Columns.Add("UserName", typeof(string));
                dtUsers.Columns.Add("Mobile", typeof(string));
                dtUsers.Columns.Add("School", typeof(string));
                dtUsers.Columns.Add("FirstName", typeof(string));
                dtUsers.Columns.Add("ClassId", typeof(string));
                dtUsers.Columns.Add("SectionName", typeof(string));
                dtUsers.Columns.Add("AdmissionId", typeof(string));
                dtUsers.Columns.Add("Country", typeof(string));
                dtUsers.Columns.Add("StateName", typeof(string));
                dtUsers.Columns.Add("City", typeof(string));
                dtUsers.Columns.Add("SchoolId", typeof(string));
                
                using (var stream = System.IO.File.Open(newpath, FileMode.Open, FileAccess.Read))
                {
                    using (var reader = ExcelReaderFactory.CreateReader(stream))
                    {
                        while (reader.Read()) //Each row of the file
                        {
                            DataRow row = dtUsers.NewRow();
                            row["UserName"] = reader.GetValue(0).ToString();
                            row["Mobile"] = reader.GetValue(1).ToString();
                            row["School"] = reader.GetValue(2).ToString();
                            row["FirstName"] = reader.GetValue(3).ToString();
                            row["ClassId"] = reader.GetValue(4).ToString();
                            row["SectionName"] = reader.GetValue(5).ToString();
                            row["AdmissionId"] = reader.GetValue(6).ToString();
                            row["Country"] = reader.GetValue(7).ToString();
                            row["StateName"] = reader.GetValue(8).ToString();
                            row["City"] = reader.GetValue(9).ToString();
                            row["SchoolId"] = schoolid;
                           
                            dtUsers.Rows.Add(row);
                        }
                        if (dtUsers.Rows.Count > 1)
                        {
                            DataRow row = dtUsers.Rows[0];
                            dtUsers.Rows.Remove(row);
                            ds = DataUploads(dtUsers, filename, path);
                            if (ds != null && ds.Tables.Count > 0)
                            {
                                dt = ds.Tables[0];
                            }
                            
                        }
                    }
                }
                if (dt != null)
                    return new APIResponse(Convert.ToInt16(HttpStatusCode.OK), Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.OK), dt);
                else if (dt == null)
                    return new APIResponse(Convert.ToInt16(HttpStatusCode.NotFound), Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.NotFound), null);
                else
                    throw new ApiException(Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.InternalServerError));

            }
            catch (Exception ex)
            {
                ExceptionLog(MethodBase.GetCurrentMethod().Name, "", ex);

                throw new ApiException(Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.InternalServerError));
            }
          
        }
        [HttpGet]
        [Route("api/Getallstudentstobeassigned")]
        public APIResponse Getallstudentstobeassigned()
        {
            List<Tbl_M_UserInfo> uws = Getallstudents();
            //List<sec> subusers = rep.Get(x => x.UserId == Userid).ToList();
            if (uws != null)
                return new APIResponse(Convert.ToInt16(HttpStatusCode.OK), Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.OK), uws);
            else if (uws == null)
                return new APIResponse(Convert.ToInt16(HttpStatusCode.NotFound), Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.NotFound), null);
            else
                throw new ApiException(Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.InternalServerError));

        }
        [HttpGet]
        [Route("api/Getassignedstudents")]
        public APIResponse Getassignedstudents(int Id)
        {
            List<Tbl_M_UserInfo> uws = Getassignedstudentslist(Id);
            //List<sec> subusers = rep.Get(x => x.UserId == Userid).ToList();
            if (uws != null)
                return new APIResponse(Convert.ToInt16(HttpStatusCode.OK), Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.OK), uws);
            else if (uws == null)
                return new APIResponse(Convert.ToInt16(HttpStatusCode.NotFound), Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.NotFound), null);
            else
                throw new ApiException(Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.InternalServerError));

        }
        [HttpGet]
        [Route("api/Filedata")]
        public APIResponse Filedata(int schoolid)
        {
            List<Filedata> uws = Getfiledata(schoolid);
            //List<sec> subusers = rep.Get(x => x.UserId == Userid).ToList();
            if (uws != null)
                return new APIResponse(Convert.ToInt16(HttpStatusCode.OK), Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.OK), uws);
            else if (uws == null)
                return new APIResponse(Convert.ToInt16(HttpStatusCode.NotFound), Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.NotFound), null);
            else
                throw new ApiException(Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.InternalServerError));

        }
        [HttpGet]
        [Route("api/Studentstobeassigned")]
        public APIResponse Studentstobeassigned(int Id)
        {
            List<Tbl_M_UserInfo> uws = Getallstudents().Where(x=>x.SchoolId== Id.ToString()).ToList();

            //List<sec> subusers = rep.Get(x => x.UserId == Userid).ToList();
            if (uws != null)
                return new APIResponse(Convert.ToInt16(HttpStatusCode.OK), Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.OK), uws);
            else if (uws == null)
                return new APIResponse(Convert.ToInt16(HttpStatusCode.NotFound), Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.NotFound), null);
            else
                throw new ApiException(Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.InternalServerError));
        }
        [HttpGet]
        [Route("api/Assignstudentstologiq")]
        public APIResponse Assignstudentstologiq(int Countofstudents, int SchoolId)
        {
            List<Tbl_M_UserInfo> uws = Getallstudents().Where(x => x.SchoolId == SchoolId.ToString()).Take(Countofstudents).ToList();
            bool status = updatetoassigned(uws);
            if (uws != null)
                return new APIResponse(Convert.ToInt16(HttpStatusCode.OK), Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.OK), uws);
            else if (uws == null)
                return new APIResponse(Convert.ToInt16(HttpStatusCode.NotFound), Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.NotFound), null);
            else
                throw new ApiException(Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.InternalServerError));
        }
        [HttpGet]
        [Route("api/Classwithcount")]
        public APIResponse Classwithcount(int SchoolId)
        {
            List<Classdata> uws = Classeslist(SchoolId);
            if (uws != null)
                return new APIResponse(Convert.ToInt16(HttpStatusCode.OK), Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.OK), uws);
            else if (uws == null)
                return new APIResponse(Convert.ToInt16(HttpStatusCode.NotFound), Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.NotFound), null);
            else
                throw new ApiException(Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.InternalServerError));
        }
        [HttpGet]
        [Route("api/Unassignedusers")]
        public APIResponse Unassignedusers(int Sectionid)
        {
            List<Tbl_M_UserInfo> uws = Userdata(Sectionid);
            if (uws != null)
                return new APIResponse(Convert.ToInt16(HttpStatusCode.OK), Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.OK), uws);
            else if (uws == null)
                return new APIResponse(Convert.ToInt16(HttpStatusCode.NotFound), Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.NotFound), null);
            else
                throw new ApiException(Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.InternalServerError));
        }
        [HttpGet]
        [Route("api/Schooldashboard")]
        public APIResponse Schooldashboard(int Schooldid)
        {
            Schooldashboard uws = Getschooldashboard(Schooldid);
            if (uws != null)
                return new APIResponse(Convert.ToInt16(HttpStatusCode.OK), Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.OK), uws);
            else if (uws == null)
                return new APIResponse(Convert.ToInt16(HttpStatusCode.NotFound), Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.NotFound), null);
            else
                throw new ApiException(Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.InternalServerError));
        }

        
            [HttpPost]
        [Route("api/Changepassword")]

        public APIResponse Changepassword([FromUri] string password,int Id)
        {
            bool status = Updateteacherpassword(password, Id);
            if (status)
                return new APIResponse(Convert.ToInt16(HttpStatusCode.OK), Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.OK), status);
            else
                throw new ApiException(Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.InternalServerError));
        }
        [HttpPost]
        [Route("api/Changeschoolpassword")]

        public APIResponse Changeschoolpassword([FromUri] string password, int Id)
        {
            bool status = Updateschoolpassword(password, Id);
            if (status)
                return new APIResponse(Convert.ToInt16(HttpStatusCode.OK), Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.OK), status);
            else
                throw new ApiException(Enum.GetName(typeof(Custom.StatusCodeMessages), HttpStatusCode.InternalServerError));
        }
    }
}