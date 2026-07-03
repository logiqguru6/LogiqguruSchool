using LogiqguruSchool.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using System.Web.Security;

namespace LogiqguruSchool.Controllers
{
    [Authorize(Roles = "Home")]
    [CustomAuthorization(LoginPage = "~/Account/Login")]
    public class HomeController : Controller
    {
        string ApiUrl = WebConfigurationManager.AppSettings["ApiUrl"];
        string LqApiUrl = WebConfigurationManager.AppSettings["LqApiUrl"];
        public async Task<ActionResult> Index()
        {
            string cookieName = FormsAuthentication.FormsCookieName; //Find cookie name
            HttpCookie authCookie = HttpContext.Request.Cookies[cookieName]; //Get the cookie by it's name
            FormsAuthenticationTicket ticket = FormsAuthentication.Decrypt(authCookie.Value); //Decrypt it
            int schoolid = Convert.ToInt32(ticket.Name);
            HttpClient clientAPI = new HttpClient();
            HttpResponseMessage APIResponse = await clientAPI.GetAsync(ApiUrl + "/api/Schooldashboard?Schooldid=" + schoolid);
            MyResponse data = JsonConvert.DeserializeObject<MyResponse>(APIResponse.Content.ReadAsStringAsync().Result);
            Schooldashboard schooldata = JsonConvert.DeserializeObject<Schooldashboard>(data.Result.ToString());
            return View(schooldata);
        }

        public async Task<ActionResult> Teacher(int? id)
        {
            string cookieName = FormsAuthentication.FormsCookieName; //Find cookie name
            HttpCookie authCookie = HttpContext.Request.Cookies[cookieName]; //Get the cookie by it's name
            FormsAuthenticationTicket ticket = FormsAuthentication.Decrypt(authCookie.Value); //Decrypt it
            int schoolid = Convert.ToInt32(ticket.Name);
            if (id.HasValue) {
                ViewBag.Sections = await Getsectionsdatabasedonteacherid(id);
                return View(await Getteachersbyid(id));
            }
            else
                ViewBag.Sections = await GetAllSectionsofschool(schoolid);
            return View();
        }
        //public async Task<List<TBL_M_SCHOOLDATA>> SchoolList()
        //{
        //    HttpClient clientAPI = new HttpClient();
        //    HttpResponseMessage APIResponse = await clientAPI.GetAsync(ApiUrl + "/api/SchoolList");
        //    MyResponse data = JsonConvert.DeserializeObject<MyResponse>(APIResponse.Content.ReadAsStringAsync().Result);
        //    List<TBL_M_SCHOOLDATA> sCHOOLDATA = JsonConvert.DeserializeObject<List<TBL_M_SCHOOLDATA>>(data.Result.ToString());
        //    return (sCHOOLDATA);
        //}
        [HttpPost]
        public async Task<ActionResult> Teacher(TBL_M_TEACHERDATA data,int[] assignedclasses)
        {
            var str = String.Join(",", assignedclasses);

            string cookieName = FormsAuthentication.FormsCookieName; //Find cookie name
            HttpCookie authCookie = HttpContext.Request.Cookies[cookieName]; //Get the cookie by it's name
            FormsAuthenticationTicket ticket = FormsAuthentication.Decrypt(authCookie.Value); //Decrypt it
            data.Id = Convert.ToInt64(ticket.Name); //You have the UserName!
            HttpClient clientAPI = new HttpClient();
            HttpResponseMessage APIResponse = null;
            APIResponse = await clientAPI.PostAsJsonAsync<TBL_M_TEACHERDATA>(ApiUrl + "/api/Teacher?sections="+ str, data);
            string result = APIResponse.Content.ReadAsStringAsync().Result;
            return RedirectToAction("Getteachers", "Home");
        }

        public async Task<ActionResult> Getteachers()
        {
            string cookieName = FormsAuthentication.FormsCookieName; //Find cookie name
            HttpCookie authCookie = HttpContext.Request.Cookies[cookieName]; //Get the cookie by it's name
            FormsAuthenticationTicket ticket = FormsAuthentication.Decrypt(authCookie.Value); //Decrypt it
            int schoolid = Convert.ToInt32(ticket.Name);
            HttpClient clientAPI = new HttpClient();
            HttpResponseMessage APIResponse = await clientAPI.GetAsync(ApiUrl + "/api/TeacherList?schoolid="+ schoolid);
            MyResponse data = JsonConvert.DeserializeObject<MyResponse>(APIResponse.Content.ReadAsStringAsync().Result);
            List<TBL_M_TEACHERDATA> teacherDATA = JsonConvert.DeserializeObject<List<TBL_M_TEACHERDATA>>(data.Result.ToString());
            return View(teacherDATA);
        }
        public async Task<TBL_M_TEACHERDATA> Getteachersbyid(int? id)
        {
            HttpClient clientAPI = new HttpClient();
            HttpResponseMessage APIResponse = await clientAPI.GetAsync(ApiUrl + "/api/Teacherbyid?id=" + id);
            MyResponse data = JsonConvert.DeserializeObject<MyResponse>(APIResponse.Content.ReadAsStringAsync().Result);
            TBL_M_TEACHERDATA teacherDATA = JsonConvert.DeserializeObject<TBL_M_TEACHERDATA>(data.Result.ToString());
            return (teacherDATA);
        }
        public async Task<ActionResult> Classes()
        {
            string cookieName = FormsAuthentication.FormsCookieName; //Find cookie name
            HttpCookie authCookie = HttpContext.Request.Cookies[cookieName]; //Get the cookie by it's name
            FormsAuthenticationTicket ticket = FormsAuthentication.Decrypt(authCookie.Value); //Decrypt it
            int schoolid = Convert.ToInt32(ticket.Name);
            HttpClient clientAPI = new HttpClient();
            HttpResponseMessage APIResponse = await clientAPI.GetAsync(ApiUrl + "/api/Classlist?schoolid="+schoolid);
            MyResponse data = JsonConvert.DeserializeObject<MyResponse>(APIResponse.Content.ReadAsStringAsync().Result);
            List<Classwithsections> classdata = JsonConvert.DeserializeObject<List<Classwithsections>>(data.Result.ToString());
            return View(classdata);
        }
        public async Task<ActionResult> AssignSections(int classid)
        {
            HttpClient clientAPI = new HttpClient();
            string cookieName = FormsAuthentication.FormsCookieName; //Find cookie name
            HttpCookie authCookie = HttpContext.Request.Cookies[cookieName]; //Get the cookie by it's name
            FormsAuthenticationTicket ticket = FormsAuthentication.Decrypt(authCookie.Value); //Decrypt it
            int schoolid = Convert.ToInt32(ticket.Name);
            HttpResponseMessage APIResponse = await clientAPI.GetAsync(ApiUrl + "/api/Classlist?schoolid=" + schoolid);
            MyResponse data = JsonConvert.DeserializeObject<MyResponse>(APIResponse.Content.ReadAsStringAsync().Result);
            List<TBL_M_CLASS> classdata = JsonConvert.DeserializeObject<List<TBL_M_CLASS>>(data.Result.ToString());
            ViewBag.Classes = classdata;
           
            return View(await GetSectionsofschool(classid, schoolid));
        }
        [HttpPost]
        public async Task<ActionResult> Assignsections(string[] sections, int ClassId)
        {
            var str = String.Join(",", sections);
            string cookieName = FormsAuthentication.FormsCookieName; //Find cookie name
            HttpCookie authCookie = HttpContext.Request.Cookies[cookieName]; //Get the cookie by it's name
            FormsAuthenticationTicket ticket = FormsAuthentication.Decrypt(authCookie.Value); //Decrypt it
            long schoolid = Convert.ToInt64(ticket.Name);
            HttpClient clientAPI = new HttpClient();
            HttpResponseMessage APIResponse = null;
            APIResponse = await clientAPI.PostAsJsonAsync<TBL_M_TEACHERDATA>(ApiUrl + "/api/Assignsections?sections=" + str + "&ClassId=" + ClassId + "&schoolid=" + schoolid, null);
            string result = APIResponse.Content.ReadAsStringAsync().Result;

            return RedirectToAction("Classes", "Home");
        }

        [HttpPost]
        public async Task<ActionResult> EditAssignsections(List<TBL_M_SECTIONS> sections, int ClassId)
        {
            string cookieName = FormsAuthentication.FormsCookieName; //Find cookie name
            HttpCookie authCookie = HttpContext.Request.Cookies[cookieName]; //Get the cookie by it's name
            FormsAuthenticationTicket ticket = FormsAuthentication.Decrypt(authCookie.Value); //Decrypt it
            long schoolid = Convert.ToInt64(ticket.Name);
            HttpClient clientAPI = new HttpClient();
            HttpResponseMessage APIResponse = null;
            APIResponse = await clientAPI.PostAsJsonAsync<List<TBL_M_SECTIONS>>(ApiUrl + "/api/EditAssignsections?ClassId=" + ClassId + "&schoolid=" + schoolid, sections);
            string result = APIResponse.Content.ReadAsStringAsync().Result;
            return RedirectToAction("Getteachers", "Home");
        }
        public PartialViewResult Getchaptersections(long? NoOfSections)
        {
            return PartialView("~/Views/Shared/_Questionpapersection.cshtml", NoOfSections);
        }
        public async Task<List<TBL_M_SECTIONS>> GetSectionsofschool(int? classid, int? schoolid)
        {
            HttpClient clientAPI = new HttpClient();
            HttpResponseMessage APIResponse = await clientAPI.GetAsync(ApiUrl + "/api/Getsections?classid=" + classid + "&schoolid=" + schoolid);
            MyResponse data = JsonConvert.DeserializeObject<MyResponse>(APIResponse.Content.ReadAsStringAsync().Result);
            List<TBL_M_SECTIONS> sectiondata = JsonConvert.DeserializeObject<List<TBL_M_SECTIONS>>(data.Result.ToString());
            return (sectiondata);
        }
        public async Task<List<Sections>> GetAllSectionsofschool(int? schoolid)
        {
            HttpClient clientAPI = new HttpClient();
            HttpResponseMessage APIResponse = await clientAPI.GetAsync(ApiUrl + "/api/GetAllSectionsofschool?schoolid=" + schoolid);
            MyResponse data = JsonConvert.DeserializeObject<MyResponse>(APIResponse.Content.ReadAsStringAsync().Result);
            List<Sections> sectiondata = JsonConvert.DeserializeObject<List<Sections>>(data.Result.ToString());
            return (sectiondata);
        }

        public async Task<List<Sections>> Getsectionsdatabasedonteacherid(int? teacherid)
        {
            string cookieName = FormsAuthentication.FormsCookieName; //Find cookie name
            HttpCookie authCookie = HttpContext.Request.Cookies[cookieName]; //Get the cookie by it's name
            FormsAuthenticationTicket ticket = FormsAuthentication.Decrypt(authCookie.Value); //Decrypt it
            int schoolid = Convert.ToInt32(ticket.Name);
            HttpClient clientAPI = new HttpClient();
            HttpResponseMessage APIResponse = await clientAPI.GetAsync(ApiUrl + "/api/Getsectionsdatabasedonteacherid?teacherid=" + teacherid+ "&schoolid="+ schoolid);
            MyResponse data = JsonConvert.DeserializeObject<MyResponse>(APIResponse.Content.ReadAsStringAsync().Result);
            List<Sections> sectiondata = JsonConvert.DeserializeObject<List<Sections>>(data.Result.ToString());
            return (sectiondata);
        }
        public async Task<ActionResult> Deleteteacher(int teacherid)
        {
            HttpClient clientAPI = new HttpClient();
            HttpResponseMessage APIResponse = null;
            APIResponse = await clientAPI.PutAsJsonAsync<TBL_M_SCHOOLDATA>(ApiUrl + "/api/DeleteTeacher?Teacherid="+teacherid, null);
            string result = APIResponse.Content.ReadAsStringAsync().Result;
            return RedirectToAction("Getteachers", "Home");
        }
        public async Task<ActionResult> Studentdata(int Id)
        {
            HttpClient clientAPI = new HttpClient();
            HttpResponseMessage APIResponse = null;
            APIResponse = await clientAPI.GetAsync(LqApiUrl + "api/Account/Studentsdata?Sectionid=" + Id);
            MyResponse data = JsonConvert.DeserializeObject<MyResponse>(APIResponse.Content.ReadAsStringAsync().Result);
            List<Studentsdatafromsectionid> sectiondata = JsonConvert.DeserializeObject<List<Studentsdatafromsectionid>>(data.Result.ToString());
            return View(sectiondata);
        }
        //public async Task<ActionResult> Sectionslist(int Id)
        //{
        //    HttpClient clientAPI = new HttpClient();
        //    HttpResponseMessage APIResponse = null;
        //    APIResponse = await clientAPI.GetAsync(LqApiUrl + "api/Account/Studentsdata?Sectionid=" + Id);
        //    MyResponse data = JsonConvert.DeserializeObject<MyResponse>(APIResponse.Content.ReadAsStringAsync().Result);
        //    List<Studentsdatafromsectionid> sectiondata = JsonConvert.DeserializeObject<List<Studentsdatafromsectionid>>(data.Result.ToString());
        //    return View(sectiondata);
        //}
        public async Task<ActionResult> Classlist()
        {
            string cookieName = FormsAuthentication.FormsCookieName; //Find cookie name
            HttpCookie authCookie = HttpContext.Request.Cookies[cookieName]; //Get the cookie by it's name
            FormsAuthenticationTicket ticket = FormsAuthentication.Decrypt(authCookie.Value); //Decrypt it
            int schoolid = Convert.ToInt32(ticket.Name);
            HttpClient clientAPI = new HttpClient();
            HttpResponseMessage APIResponse = null;
            APIResponse = await clientAPI.GetAsync(ApiUrl + "api/Classwithcount?SchoolId=" + schoolid);
            MyResponse data = JsonConvert.DeserializeObject<MyResponse>(APIResponse.Content.ReadAsStringAsync().Result);
            List<Classdata> classdata = JsonConvert.DeserializeObject<List<Classdata>>(data.Result.ToString());
            return View(classdata);
        }
        public async Task<ActionResult> Unassignedstudents(int Id)
        {
            HttpClient clientAPI = new HttpClient();
            HttpResponseMessage APIResponse = null;
            APIResponse = await clientAPI.GetAsync(ApiUrl + "api/Unassignedusers?Sectionid=" + Id);
            MyResponse data = JsonConvert.DeserializeObject<MyResponse>(APIResponse.Content.ReadAsStringAsync().Result);
            List<Tbl_M_UserInfo> sectiondata = JsonConvert.DeserializeObject<List<Tbl_M_UserInfo>>(data.Result.ToString());
            return View(sectiondata);
        }
        public async Task<ActionResult> Drillhistory(int id)
        {
                HttpClient clientAPI = new HttpClient();
                HttpResponseMessage APIResponse = await clientAPI.GetAsync(LqApiUrl + "/api/Curriculam/Getworksheethistory?SubUserId=" + id);
                MyResponse data = JsonConvert.DeserializeObject<MyResponse>(APIResponse.Content.ReadAsStringAsync().Result);
                List<Worksheethistory> Wlist = JsonConvert.DeserializeObject<List<Worksheethistory>>(data.Result.ToString());
                return View(Wlist);
        }
        public async Task<ActionResult> Curriculumsummary(int Cqid,int id)
        {
            HttpClient clientAPI = new HttpClient();
            HttpResponseMessage APIResponse = await clientAPI.GetAsync(LqApiUrl + "/api/Curriculum/Curriculumsummary?Cqid=" + Cqid + "&SubUserId=" + id + "&chapterid=" + 1);
            MyResponse data = JsonConvert.DeserializeObject<MyResponse>(APIResponse.Content.ReadAsStringAsync().Result);
            HttpCookie cookie = Request.Cookies["Userdata"];
            List<Questionscurriculum> Qlist = JsonConvert.DeserializeObject<List<Questionscurriculum>>(data.Result.ToString());
            return View(Qlist);
        }
        public ActionResult Changepassword()
        {

            return View();
        }
        [HttpPost]
        public async Task<ActionResult> Changepassword(string password, string Confirmpassword)
        {

            if (password == Confirmpassword)
            {
                string cookieName = FormsAuthentication.FormsCookieName; //Find cookie name
                HttpCookie authCookie = HttpContext.Request.Cookies[cookieName]; //Get the cookie by it's name
                FormsAuthenticationTicket ticket = FormsAuthentication.Decrypt(authCookie.Value); //Decrypt it
                int schoolid = Convert.ToInt32(ticket.Name);
                HttpClient clientAPI = new HttpClient();
                HttpResponseMessage APIResponse = null;
                APIResponse = await clientAPI.PostAsync(ApiUrl + "/api/Changeschoolpassword?password=" + password + "&Id=" + schoolid, null);
                MyResponse myResponse = JsonConvert.DeserializeObject<MyResponse>(APIResponse.Content.ReadAsStringAsync().Result);
                TempData["Error"] = "Password Updated.";

            }
            else
                TempData["Error"] = "Password and Confirm password doesn't match.";

            return View();
        }

    }
}