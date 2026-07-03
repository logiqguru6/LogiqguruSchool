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
    public class AccountController : Controller
    {
        string ApiUrl = WebConfigurationManager.AppSettings["ApiUrl"];

        // GET: Account
        public ActionResult Login()
        {

            return View();
        }
        [HttpPost]
        public async Task<ActionResult> Login(string Id, string Password)
        {
            TBL_M_SCHOOLDATA data = new TBL_M_SCHOOLDATA();
            HttpClient clientAPI = new HttpClient();
            HttpResponseMessage APIResponse = null;
            APIResponse = await clientAPI.GetAsync(ApiUrl + "/api/Login?username=" + Id + "&password=" + Password);
            MyResponse myResponse = JsonConvert.DeserializeObject<MyResponse>(APIResponse.Content.ReadAsStringAsync().Result);
            if (myResponse.StatusCode == Convert.ToInt16(HttpStatusCode.OK))
            {
                data = JsonConvert.DeserializeObject<TBL_M_SCHOOLDATA>(myResponse.Result.ToString());
                FormsAuthentication.SetAuthCookie(data.Id.ToString(), true);
                if (Response.Cookies.Count > 0)
                {
                    foreach (string s in Response.Cookies.AllKeys)
                    {
                        if (s == FormsAuthentication.FormsCookieName)
                            Response.Cookies[s].Expires = DateTime.Now.AddYears(1);
                    }
                }
                var schooldata = new HttpCookie("Userdata");
                schooldata.Expires = DateTime.Now.AddHours(48);
                schooldata.Values.Add("School_name", data.School_name.ToString());
                schooldata.Values.Add("School_logo", data.School_logo.ToString());
                Response.Cookies.Add(schooldata);
                return RedirectToAction("Index", "Home");
            }
            else
                return View();
        }
        public ActionResult TeacherLogin()
        {
            return View();
        }
        [HttpPost]
        public async Task<ActionResult> TeacherLogin(string Id, string Password)
        {
            Teacherwithschool data = new Teacherwithschool();
            HttpClient clientAPI = new HttpClient();
            HttpResponseMessage APIResponse = null;
            APIResponse = await clientAPI.GetAsync(ApiUrl + "/api/TeacherLogin?username=" + Id + "&password=" + Password);
            MyResponse myResponse = JsonConvert.DeserializeObject<MyResponse>(APIResponse.Content.ReadAsStringAsync().Result);
            
                if (myResponse.StatusCode == Convert.ToInt16(HttpStatusCode.OK))
                {
                data = JsonConvert.DeserializeObject<Teacherwithschool>(myResponse.Result.ToString());

                if (data.EmailId != null)
                {
                    FormsAuthentication.SetAuthCookie(data.Teacher_Id.ToString(), true);
                    if (Response.Cookies.Count > 0)
                    {
                        foreach (string s in Response.Cookies.AllKeys)
                        {
                            if (s == FormsAuthentication.FormsCookieName)
                                Response.Cookies[s].Expires = DateTime.Now.AddYears(1);
                        }

                    }
                }
                var teacherdata = new HttpCookie("Userdata");
                teacherdata.Expires = DateTime.Now.AddHours(48);
                teacherdata.Values.Add("teachername", data.TeacherName.ToString());
                teacherdata.Values.Add("logo", data.Schoollogo.ToString()); 

                Response.Cookies.Add(teacherdata);
                return RedirectToAction("Index", "Teacher");

            }
            else
                return View();
        }
        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            return RedirectToAction("Login", "Account");
        }
        public ActionResult TeacherLogout()
        {
            FormsAuthentication.SignOut();
            return RedirectToAction("TeacherLogin", "Account");
        }
    }
}