using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using AppLib;
using Kendo.DynamicLinqCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using OSF.Models;
using OSF.Models.OSF;

namespace OSF.Controllers
{
    
    public class TSettingOperatorController : Controller
    {
        string iStrSessNRP, iStrSessNama, iStrSessDistrik, iStrSessGPID, iStrRemarks;
        private AppsContext db_osf;
        private static string baseUrls = new LibBaseUrl().getBaseUrl();
        private static string reportUrl = new LibBaseUrl().getReportUrl();
        private static string reportFtwOpa = new LibBaseUrl().getReportFtwOpa();
        public TSettingOperatorController(AppsContext ctx_osf)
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

            if (!GeneralClass.IsValidPermission(db_osf, 405, iStrSessGPID, GeneralClass.Action.Read, ref iStrRemarks))
            {
                return RedirectToAction("Index", "Unauthorized");
            }

            ViewBag.leftmenu = this.loadMenu();
            ViewBag.reportFtwOpa = reportFtwOpa;

            ViewBag.units = db_osf.vw_ewacs_unit.ToList();
           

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
                var data = db_osf.vw_ewacs_unit.OrderBy(f => f.UnitEqNum);
                return Json(data.ToDataSourceResult(req));
            }
            catch (Exception ex)
            {
                return Json(new { status = false, Total = 0, Data = JsonConvert.DeserializeObject("[]"), remarks = ex.Message.ToString() });
            }
        }

        [HttpGet]
        public JsonResult GetDDOperator()
        {
            pv_CustLoadSession();
            try
            {
                var data = db_osf.vw_dwh_employee.Where(f => EF.Functions.Like(f.POS_TITLE, "%OPERATOR%")).ToList();
                return Json(new { data = data, total = data.Count(), status = true, remarks = "Success" });
            }
            catch (Exception ex)
            {
                return Json(new { data = JsonConvert.DeserializeObject("[]"), total = 0, status = false, remarks = ex.Message.ToString() });
            }
        }

        [HttpPost]
        public JsonResult AjaxInsert([FromBody] List<tbl_t_setting_operator> stbl_t_setting_operator)
        {
            string actionName = this.ControllerContext.RouteData.Values["action"].ToString();
            string controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            pv_CustLoadSession();


            try
            {
                if (!GeneralClass.IsValidPermission(db_osf, 405, iStrSessGPID, GeneralClass.Action.Insert, ref iStrRemarks))
                {
                    return this.Json(new { status = false, remarks = iStrRemarks });
                }

                var iSessNrp = iStrSessNRP;
                var returnValue = tbl_t_setting_operator.Insert(db_osf, stbl_t_setting_operator, iSessNrp);
                return Json(new { returnValue.status, returnValue.remarks });
            }
            catch (Exception ex)
            {
                return Json(new { status = false, remarks = ex.Message.ToString() });
            } 

        }

        public IActionResult CheckSettingOperator()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("islogin")))
            {
                return Redirect(baseUrls + "/Login");
            }

            this.pv_CustLoadSession();

            if (!GeneralClass.IsValidPermission(db_osf, 405, iStrSessGPID, GeneralClass.Action.Read, ref iStrRemarks))
            {
                return RedirectToAction("Index", "Unauthorized");
            }

            ViewBag.leftmenu = this.loadMenu();
            ViewBag.setting_operator = db_osf.vw_setting_operator.ToList();

            return View("CheckSettingOperator");
        }


        [HttpPost]
        public JsonResult AjaxReadCheckSettingOperator([FromBody] DataSourceRequest req)
        {
            string actionName = this.ControllerContext.RouteData.Values["action"].ToString();
            string controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            pv_CustLoadSession();

            try
            {
                var data = db_osf.vw_setting_operator.OrderByDescending(f => f.tanggal);
                return Json(data.ToDataSourceResult(req));
            }
            catch (Exception ex)
            {
                return Json(new { status = false, Total = 0, Data = JsonConvert.DeserializeObject("[]"), remarks = ex.Message.ToString() });
            }
        }

    }
}