using LogiqguruSchool.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using System.Web.Security;

namespace LogiqguruSchool.Controllers
{
    [Authorize(Roles="Teacher")]
    [CustomAuthorization(LoginPage = "~/Account/TeacherLogin")]
    public class TeacherController : Controller
    {
        string ApiUrl = WebConfigurationManager.AppSettings["ApiUrl"];
        string LqApiUrl = WebConfigurationManager.AppSettings["LqApiUrl"];
        // GET: Teacher
        public async Task<ActionResult> Index()
        {
            await Viewbagsection(null);
            return View();
        }
        public async Task<ActionResult> Getchapterstoactivate(int sectionid)
        {
            await Viewbagsection(null);

            return View();
        }
        public async Task<ActionResult> Sections()
        {
            string cookieName = FormsAuthentication.FormsCookieName; //Find cookie name
            HttpCookie authCookie = HttpContext.Request.Cookies[cookieName]; //Get the cookie by it's name
            FormsAuthenticationTicket ticket = FormsAuthentication.Decrypt(authCookie.Value); //Decrypt it
            int teacherid = Convert.ToInt32(ticket.Name);
            HttpClient clientAPI = new HttpClient();
            HttpResponseMessage APIResponse = await clientAPI.GetAsync(ApiUrl + "/api/Getsectionsdatabasedonteacher?teacherid=" + teacherid);
            MyResponse data = JsonConvert.DeserializeObject<MyResponse>(APIResponse.Content.ReadAsStringAsync().Result);
            List<Sections> sectiondata = JsonConvert.DeserializeObject<List<Sections>>(data.Result.ToString());
            ViewBag.Sections = sectiondata;
            return View(sectiondata);
        }
        public async Task<ActionResult> AssignSections(int SectionId, int ClassId)
        {
            await Viewbagsection(null);

            List<Tbl_Curriculamworksheets> process = new List<Tbl_Curriculamworksheets>();
            HttpClient clientAPI = new HttpClient();
            HttpResponseMessage APIResponseuser = await clientAPI.GetAsync(LqApiUrl + "/api/Account/Userdata?Sectionid=" + SectionId);
            MyResponse datauser = JsonConvert.DeserializeObject<MyResponse>(APIResponseuser.Content.ReadAsStringAsync().Result);
            if (datauser.Result != null)
            {
                Tbl_Subusers Userdata = JsonConvert.DeserializeObject<Tbl_Subusers>(datauser.Result.ToString());
                HttpResponseMessage APIResponse = await clientAPI.GetAsync(LqApiUrl + "/api/Curriculam/Curriculamchapters?Subuserid=" + Userdata.SubUserId);
                MyResponse data = JsonConvert.DeserializeObject<MyResponse>(APIResponse.Content.ReadAsStringAsync().Result);
                List<Chapterdata> Qlist = JsonConvert.DeserializeObject<List<Chapterdata>>(data.Result.ToString());
                HttpResponseMessage APIResponseview = await clientAPI.GetAsync(LqApiUrl + "/api/Curriculam/Curriculumdrillsprocess?&SubUserId=" + Userdata.SubUserId);
                MyResponse dataview = JsonConvert.DeserializeObject<MyResponse>(APIResponseview.Content.ReadAsStringAsync().Result);
                List<Tbl_Curriculamworksheets> Viewlist = JsonConvert.DeserializeObject<List<Tbl_Curriculamworksheets>>(dataview.Result.ToString());
                ViewBag.Process = Viewlist;
                HttpResponseMessage APIResponseforchapters = await clientAPI.GetAsync(LqApiUrl + "/api/Curriculam/GetCurriculumchapters?ClassId=" + ClassId);
                MyResponse forchapters = JsonConvert.DeserializeObject<MyResponse>(APIResponseforchapters.Content.ReadAsStringAsync().Result);

                ViewBag.Chapters = JsonConvert.DeserializeObject<List<Chapterdata>>(forchapters.Result.ToString());
                return View(Qlist);

            }
            return View();
        }
        public async Task<JsonResult> Assigndate(int chapterid, int examtype, int sectionid, DateTime date)
        {
            await Viewbagsection(null);

            HttpClient clientAPI = new HttpClient();
            HttpResponseMessage APIResponse = null;
            APIResponse = await clientAPI.PostAsync(LqApiUrl + "/api/Curriculum/Assigndate?chapterid=" + chapterid + "&examtype=" + examtype + "&sectionid=" + sectionid + "&date=" + date, null);
            string result = APIResponse.Content.ReadAsStringAsync().Result;
            return Json("Success", JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> Dashboard(int sectionid)
        {
            await Viewbagsection(sectionid);
            HttpClient clientAPI = new HttpClient();
            HttpResponseMessage APIResponse = await clientAPI.GetAsync(LqApiUrl + "/api/Account/Classdashboard?Sectionid=" + sectionid);
            MyResponse data = JsonConvert.DeserializeObject<MyResponse>(APIResponse.Content.ReadAsStringAsync().Result);
            if (data.Result != null)
            {
                Classdashboard sectiondata = JsonConvert.DeserializeObject<Classdashboard>(data.Result.ToString());
                return View(sectiondata);
            }

            return View();
        }
        public async Task<ActionResult> Studentdata(int Id)
        {
            await Viewbagsection(null);
            HttpClient clientAPI = new HttpClient();
            HttpResponseMessage APIResponse = null;
            APIResponse = await clientAPI.GetAsync(LqApiUrl + "api/Account/Studentsdata?Sectionid=" + Id);
            MyResponse data = JsonConvert.DeserializeObject<MyResponse>(APIResponse.Content.ReadAsStringAsync().Result);
            List<Studentsdatafromsectionid> sectiondata = JsonConvert.DeserializeObject<List<Studentsdatafromsectionid>>(data.Result.ToString());
            return View(sectiondata);
        }
        public async Task<ActionResult> Drillhistory(int id)
        {
            await Viewbagsection(null);

            HttpClient clientAPI = new HttpClient();
            HttpResponseMessage APIResponse = await clientAPI.GetAsync(LqApiUrl + "/api/Curriculam/Getworksheethistory?SubUserId=" + id);
            MyResponse data = JsonConvert.DeserializeObject<MyResponse>(APIResponse.Content.ReadAsStringAsync().Result);
            List<Worksheethistory> Wlist = JsonConvert.DeserializeObject<List<Worksheethistory>>(data.Result.ToString());
            return View(Wlist);
        }
        public async Task<ActionResult> Curriculumsummary(int Cqid, int id)
        {
            await Viewbagsection(null);

            HttpClient clientAPI = new HttpClient();
            HttpResponseMessage APIResponse = await clientAPI.GetAsync(LqApiUrl + "/api/Curriculum/Curriculumsummary?Cqid=" + Cqid + "&SubUserId=" + id + "&chapterid=" + 1);
            MyResponse data = JsonConvert.DeserializeObject<MyResponse>(APIResponse.Content.ReadAsStringAsync().Result);
            HttpCookie cookie = Request.Cookies["Userdata"];
            List<Questionscurriculum> Qlist = JsonConvert.DeserializeObject<List<Questionscurriculum>>(data.Result.ToString());
            return View(Qlist);
        }
        

        public async Task Viewbagsection(int? sectionid)
        {
            
            string cookieName = FormsAuthentication.FormsCookieName; //Find cookie name
            HttpCookie authCookie = HttpContext.Request.Cookies[cookieName]; //Get the cookie by it's name
            FormsAuthenticationTicket ticket = FormsAuthentication.Decrypt(authCookie.Value); //Decrypt it
            int teacherid = Convert.ToInt32(ticket.Name);
            HttpClient clientAPI = new HttpClient();
            HttpResponseMessage APIResponse =await clientAPI.GetAsync(ApiUrl + "/api/Getsectionsdatabasedonteacher?teacherid=" + teacherid);
            MyResponse data = JsonConvert.DeserializeObject<MyResponse>(APIResponse.Content.ReadAsStringAsync().Result);
            List<Sections> sectiondata = JsonConvert.DeserializeObject<List<Sections>>(data.Result.ToString());
            if (sectionid.HasValue)
            {
                var cookiedata = Request.Cookies["Userdata"];
                var schooldata = new HttpCookie("Userdata");
                schooldata.Expires = DateTime.Now.AddHours(48);
                schooldata.Values.Add("Sectionid", sectionid.Value.ToString());
                schooldata.Values.Add("teachername", cookiedata.Values["teachername"]);
                schooldata.Values.Add("logo", cookiedata.Values["logo"]);

                Response.Cookies.Add(schooldata);
            }
            ViewBag.Sections = sectiondata;
        }
        public async Task<ActionResult> Changepassword()
        {
            await Viewbagsection(null);

            return View();
        }
        [HttpPost]
        public async Task<ActionResult> Changepassword(string password,string Confirmpassword)
        {
            await Viewbagsection(null);

            if (password == Confirmpassword)
            {
                string cookieName = FormsAuthentication.FormsCookieName; //Find cookie name
                HttpCookie authCookie = HttpContext.Request.Cookies[cookieName]; //Get the cookie by it's name
                FormsAuthenticationTicket ticket = FormsAuthentication.Decrypt(authCookie.Value); //Decrypt it
                int teacherid = Convert.ToInt32(ticket.Name);
                HttpClient clientAPI = new HttpClient();
                HttpResponseMessage APIResponse = null;
                APIResponse = await clientAPI.PostAsync(ApiUrl + "/api/Changepassword?password=" + password + "&Id=" + teacherid,null);
                MyResponse myResponse = JsonConvert.DeserializeObject<MyResponse>(APIResponse.Content.ReadAsStringAsync().Result);
                TempData["Error"] = "Password Updated.";

            }
            else
                TempData["Error"] = "Password and Confirm password doesn't match.";

            return View();
        }

    }
}