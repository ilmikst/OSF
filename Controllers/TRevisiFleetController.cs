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
    
    public class TRevisiFleetController : Controller
    {
        string iStrSessNRP, iStrSessNama, iStrSessDistrik, iStrSessGPID, iStrRemarks;
        private AppsContext db_osf;
        private static string baseUrls = new LibBaseUrl().getBaseUrl();
        public TRevisiFleetController(AppsContext ctx_osf)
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

            if (!GeneralClass.IsValidPermission(db_osf, 406, iStrSessGPID, GeneralClass.Action.Read, ref iStrRemarks))
            {
                return RedirectToAction("Index", "Unauthorized");
            }

            ViewBag.loaders = db_osf.vw_ewacs_unit.Where(f => f.UnitEqClass == "EX");
            ViewBag.settingFleet = db_osf.tbl_t_setting_fleet.Where(f => f.is_deleted == 0 || f.is_deleted == null);
            ViewBag.unitStandby = db_osf.tbl_t_setting_fleet.Where(f => f.is_deleted == 0 && f.status == "STANDBY");
            ViewBag.unitBreakdown = db_osf.tbl_t_setting_fleet.Where(f => f.is_deleted == 0 && f.status == "BREAKDOWN");
            ViewBag.optimalSettingFleets = db_osf.vw_optimal_setting_fleet.ToList();
            ViewBag.leftmenu = this.loadMenu();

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
        public JsonResult AjaxUpdate([FromBody] List<tbl_r_history_setting_fleet> stbl_r_history_setting_fleet)
        {
            string actionName = this.ControllerContext.RouteData.Values["action"].ToString();
            string controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            pv_CustLoadSession();


            try
            {
                if (!GeneralClass.IsValidPermission(db_osf, 406, iStrSessGPID, GeneralClass.Action.Insert, ref iStrRemarks))
                {
                    return this.Json(new { status = false, remarks = iStrRemarks });
                }

                var iSessNrp = iStrSessNRP;
                var returnValue = tbl_r_history_setting_fleet.Update(db_osf, stbl_r_history_setting_fleet, iSessNrp);
                return Json(new { returnValue.status, returnValue.remarks });
            }
            catch (Exception ex)
            {
                return Json(new { status = false, remarks = ex.Message.ToString() });
            } 

        }

    }

}