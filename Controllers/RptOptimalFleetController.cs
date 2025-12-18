using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using AppLib;
using Kendo.DynamicLinqCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using OSF.Models;
using OSF.Models.OSF;

namespace OSF.Controllers
{
    public class RptOptimalFleetController : Controller
    {
        string iStrSessNRP, iStrSessNama, iStrSessDistrik, iStrSessGPID, iStrRemarks;
        private AppsContext db_osf;
        private static string baseUrls = new LibBaseUrl().getBaseUrl();
        public RptOptimalFleetController(AppsContext ctx_osf)
        {
            this.db_osf = ctx_osf;
        }

        public IActionResult Index()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("islogin")))
            {
                return Redirect(baseUrls + "/Login");
            }

            this.pv_CustLoadSession();

            if (!GeneralClass.IsValidPermission(db_osf, 501, iStrSessGPID, GeneralClass.Action.Read, ref iStrRemarks))
            {
                return RedirectToAction("Index", "Unauthorized");
            }

            ViewBag.leftmenu = this.loadMenu();

            return View();
        }



        public IActionResult View(string created_date, string created_by)
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("islogin")))
            {
                return Redirect(baseUrls + "/Login");
            }

            this.pv_CustLoadSession();

            if (!GeneralClass.IsValidPermission(db_osf, 501, iStrSessGPID, GeneralClass.Action.Read, ref iStrRemarks))
            {
                return RedirectToAction("Index", "Unauthorized");
            }

            ViewBag.leftmenu = this.loadMenu();
            ViewBag.created_date = created_date;
            ViewBag.created_by = created_by;

            return View();
        }


        private string loadMenu()
        {
            var iUrls = "";// Startup.urlSetting;
            return new MenuLeftClass().recursiveMenu(db_osf, 0, iStrSessGPID, iUrls);
        }

        private void pv_CustLoadSession()
        {
            try
            {
                iStrSessNRP = (string)HttpContext.Session.GetString("nrp");
                iStrSessNama = (string)HttpContext.Session.GetString("nama");
                iStrSessDistrik = (string)HttpContext.Session.GetString("distrik");
                iStrSessGPID = HttpContext.Session.GetString("gpId") == null ? "" : HttpContext.Session.GetString("gpId");
            }
            catch (Exception) { }
        }

        [HttpPost]
        public JsonResult AjaxRead([FromBody] DataSourceRequest req)
        {
            string actionName = this.ControllerContext.RouteData.Values["action"].ToString();
            string controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            pv_CustLoadSession();

            try
            {
                var data = db_osf.vw_optimal_fleet.OrderByDescending(f => f.created_date);
                return Json(data.ToDataSourceResult(req));
            }
            catch (Exception ex)
            {
                return Json(new { status = false, Total = 0, Data = JsonConvert.DeserializeObject("[]"), remarks = ex.Message.ToString() });
            }
        }

        
        [HttpPost]
        public JsonResult AjaxReadDetail([FromBody] DataSourceRequest req, string s_created_date)
        {
            string actionName = this.ControllerContext.RouteData.Values["action"].ToString();
            string controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            pv_CustLoadSession();

            try
            {

                // var data = db_osf.tbl_t_optimal_fleet.Where(f => Convert.ToDateTime(f.created_date).ToString("yyyy-MM-dd HH:mm:ss") == s_created_date);
                var data = db_osf.vw_optimal_fleet_detail.Where(f => f.created_date_str == s_created_date);
                return Json(data.ToDataSourceResult(req));
            }
            catch (Exception ex)
            {
                return Json(new { status = false, Total = 0, Data = JsonConvert.DeserializeObject("[]"), remarks = ex.Message.ToString() });
            }
        }
        


        [HttpGet]
        public JsonResult GetDDStage()
        {
            pv_CustLoadSession();
            try
            {
                var data = db_osf.vw_stage.ToList();
                return Json(new { data = data, total = data.Count(), status = true, remarks = "Success" });
            }
            catch (Exception ex)
            {
                return Json(new { data = JsonConvert.DeserializeObject("[]"), total = 0, status = false, remarks = ex.Message.ToString() });
            }
        }


        [HttpPost]
        public JsonResult AjaxPlanActual([FromBody] DataSourceRequest req, string sStrCreatedDate, string sStrTanggal, int sIntStage)
        {
            string actionName = this.ControllerContext.RouteData.Values["action"].ToString();
            string controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            pv_CustLoadSession();

            try
            {            
                var p1 = new SqlParameter { ParameterName = "@sStrCreatedDate", Value = sStrCreatedDate, SqlDbType = System.Data.SqlDbType.VarChar, Size = 50 };
                var p2 = new SqlParameter { ParameterName = "@sStrTanggal", Value = sStrTanggal, SqlDbType = System.Data.SqlDbType.VarChar, Size = 8 };
                var p3 = new SqlParameter { ParameterName = "@sIntStage", Value = sIntStage, SqlDbType = System.Data.SqlDbType.Int };

                var data = db_osf.cufn_reportPlanActual.FromSqlRaw("SELECT * FROM [DBO].[cufn_reportPlanActual] (@sStrCreatedDate, @sStrTanggal, @sIntStage)", p1, p2, p3).AsQueryable();

                return Json(data.ToDataSourceResult(req));
            }
            catch (Exception ex)
            {
                return Json(new { status = false, Total = 0, Data = JsonConvert.DeserializeObject("[]"), remarks = ex.Message.ToString() });
            }
        }


    }
}