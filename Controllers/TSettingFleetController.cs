using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using AppLib;
using Kendo.DynamicLinqCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using OSF.Models;
using OSF.Models.OSF;

namespace OSF.Controllers
{
    
    public class TSettingFleetController : Controller
    {
        string iStrSessNRP, iStrSessNama, iStrSessDistrik, iStrSessGPID, iStrRemarks;
        private AppsContext db_osf;
        private static string baseUrls = new LibBaseUrl().getBaseUrl();
        public TSettingFleetController(AppsContext ctx_osf)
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

            if (!GeneralClass.IsValidPermission(db_osf, 404, iStrSessGPID, GeneralClass.Action.Read, ref iStrRemarks))
            {
                return RedirectToAction("Index", "Unauthorized");
            }

            ViewBag.leftmenu = this.loadMenu();

            ViewBag.loaders = db_osf.vw_ewacs_unit.Where(f => f.UnitEqClass == "EX");
            ViewBag.settingFleet = db_osf.tbl_t_setting_fleet.Where(f => f.is_deleted == 0 || f.is_deleted == null);
            ViewBag.optimalSettingFleets = db_osf.vw_optimal_setting_fleet.ToList();
            ViewBag.iPdtyUnit = db_osf.vw_pdty_unit.ToList();
            ViewBag.iBdUnit = db_osf.vw_unit_breakdown.ToList();
            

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
        public JsonResult AjaxUpdateStatusUnit([FromBody] tbl_t_setting_fleet sParam)
        {
            string actionName = this.ControllerContext.RouteData.Values["action"].ToString();
            string controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            pv_CustLoadSession();

            try
            {
                if (!GeneralClass.IsValidPermission(db_osf, 404, iStrSessGPID, GeneralClass.Action.Edit, ref iStrRemarks))
                {
                    return this.Json(new { status = false, remarks = iStrRemarks });
                }

                sParam.modified_by = iStrSessNRP;
                sParam.modified_date = DateTime.Now;
                var returnValue = tbl_t_setting_fleet.Update(db_osf, sParam);
                return Json(new { returnValue.status, returnValue.remarks });
            }
            catch (Exception ex)
            {
                return Json(new { status = false, remarks = ex.Message.ToString() });
            }
        }


        [HttpGet]
        public JsonResult GetBreakdownUnit()
        {
            pv_CustLoadSession();
            try
            {
                var data = db_osf.vw_unit_breakdown.ToList();
                return Json(new { data = data, total = data.Count(), status = true, remarks = "Success" });
            }
            catch (Exception ex)
            {
                return Json(new { data = JsonConvert.DeserializeObject("[]"), total = 0, status = false, remarks = ex.Message.ToString() });
            }
        }

        [HttpGet]
        public JsonResult GetPdtyUnit()
        {
            pv_CustLoadSession();
            try
            {
                var data = db_osf.vw_pdty_unit.ToList();
                return Json(new { data = data, total = data.Count(), status = true, remarks = "Success" });
            }
            catch (Exception ex)
            {
                return Json(new { data = JsonConvert.DeserializeObject("[]"), total = 0, status = false, remarks = ex.Message.ToString() });
            }
        }

        // [HttpGet]
        // public JsonResult GetPdtyByUnit(string Unit)
        // {
        //     pv_CustLoadSession();
        //     try
        //     {
        //         var data = db_osf.vw_pdty_unit.Where(f => f.Unit == Unit);
        //         return Json(new { data = data, total = data.Count(), status = true, remarks = "Success" });
        //     }
        //     catch (Exception ex)
        //     {
        //         return Json(new { data = JsonConvert.DeserializeObject("[]"), total = 0, status = false, remarks = ex.Message.ToString() });
        //     }
        // }

    }
}