using LogiqguruSchool.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using System.Web.Security;

namespace LogiqguruSchool.Controllers
{
    public class UploadController : Controller
    {
        string ApiUrl = WebConfigurationManager.AppSettings["ApiUrl"];

        public async Task<ActionResult> Uploadstudentdata()
        {
            string cookieName = FormsAuthentication.FormsCookieName; //Find cookie name
            HttpCookie authCookie = HttpContext.Request.Cookies[cookieName]; //Get the cookie by it's name
            FormsAuthenticationTicket ticket = FormsAuthentication.Decrypt(authCookie.Value); //Decrypt it
            int schoolid = Convert.ToInt32(ticket.Name);
            HttpClient clientAPI = new HttpClient();
            HttpResponseMessage APIResponse = await clientAPI.GetAsync(ApiUrl + "/api/Classlist?schoolid=" + schoolid);
            MyResponse data = JsonConvert.DeserializeObject<MyResponse>(APIResponse.Content.ReadAsStringAsync().Result);
            List<Classwithsections> classdata = JsonConvert.DeserializeObject<List<Classwithsections>>(data.Result.ToString());
            return View(classdata);
        }
        [HttpPost]
        public async Task<ActionResult> UploadData(HttpPostedFileBase file)
        {
            try
            {
                if (file != null)
                {
                    string cookieName = FormsAuthentication.FormsCookieName; //Find cookie name
                    HttpCookie authCookie = HttpContext.Request.Cookies[cookieName]; //Get the cookie by it's name
                    FormsAuthenticationTicket ticket = FormsAuthentication.Decrypt(authCookie.Value); //Decrypt it
                    int schoolid = Convert.ToInt32(ticket.Name);
                    string fileName = Path.GetFileName(file.FileName);
                    string newFileName = Path.GetFileNameWithoutExtension(fileName) + DateTime.Now.ToString("MMddyyyyhhssmm") + Path.GetExtension(fileName);
                    string path = "~/UploadFiles/" + newFileName;
                    file.SaveAs(Server.MapPath(path));
                    var values = new JObject();
                    values.Add("filePath", path);
                    string orderContent = JsonConvert.SerializeObject(values);
                    HttpContent httpContent = new StringContent(orderContent, Encoding.UTF8);
                    httpContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                    HttpClient clientAPI = new HttpClient();
                    HttpResponseMessage APIResponse = null;
                    APIResponse = await clientAPI.PostAsync(ApiUrl + "/api/Uploaddata?Schoolid="+ schoolid, httpContent);
                    MyResponse data = JsonConvert.DeserializeObject<MyResponse>(APIResponse.Content.ReadAsStringAsync().Result);

                    if (APIResponse.IsSuccessStatusCode)
                        TempData["Success"] = "File Imported Successfully to progress check file info.";
                    else
                        TempData["Error"] = "File Not Uploaded.";
                }
            }
            catch (Exception ex)
            {

            }
            return RedirectToAction("Filedata", "Upload");
        }
        public async Task<ActionResult> Filedata()
        {
            string cookieName = FormsAuthentication.FormsCookieName; //Find cookie name
            HttpCookie authCookie = HttpContext.Request.Cookies[cookieName]; //Get the cookie by it's name
            FormsAuthenticationTicket ticket = FormsAuthentication.Decrypt(authCookie.Value); //Decrypt it
            int schoolid = Convert.ToInt32(ticket.Name);
            HttpClient clientAPI = new HttpClient();
            HttpResponseMessage APIResponse = await clientAPI.GetAsync(ApiUrl + "/api/Filedata?schoolid="+schoolid);
            MyResponse data = JsonConvert.DeserializeObject<MyResponse>(APIResponse.Content.ReadAsStringAsync().Result);
            List<Filedata> Filedata = JsonConvert.DeserializeObject<List<Filedata>>(data.Result.ToString());
            return View(Filedata);
        }
         public ActionResult ExportFile()
        {
            string filepath = "/UploadFiles/Logiqgurusample.xlsx";

            string fullName = Server.MapPath("~" + filepath);
            byte[] fileBytes = GetFile(fullName);
            return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, filepath);
          
        }
        byte[] GetFile(string s)
        {
            System.IO.FileStream fs = System.IO.File.OpenRead(s);
            byte[] data = new byte[fs.Length];
            int br = fs.Read(data, 0, data.Length);
            if (br != fs.Length)
                throw new System.IO.IOException(s);
            return data;
        }
    }
}