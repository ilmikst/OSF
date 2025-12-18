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

    public class MBasedIdealController : Controller
    {
        
        string iStrSessNRP, iStrSessNama, iStrSessDistrik, iStrSessGPID, iStrRemarks;
        private AppsContext db_osf;
        private static string baseUrls = new LibBaseUrl().getBaseUrl();
        public MBasedIdealController(AppsContext ctx_osf)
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

            if (!GeneralClass.IsValidPermission(db_osf, 304, iStrSessGPID, GeneralClass.Action.Read, ref iStrRemarks))
            {
                return RedirectToAction("Index", "Unauthorized");
            }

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
        public JsonResult AjaxRead([FromBody] DataSourceRequest req)
        {
            string actionName = this.ControllerContext.RouteData.Values["action"].ToString();
            string controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            pv_CustLoadSession();

            try
            {
                var data = db_osf.vw_based_ideal.Where(f => f.is_delete == 0);
                return Json(data.ToDataSourceResult(req));
            }
            catch (Exception ex)
            {
                return Json(new { status = false, Total = 0, Data = JsonConvert.DeserializeObject("[]"), remarks = ex.Message.ToString() });
            }
        }

        
        [HttpPost]
        public JsonResult AjaxInsert([FromBody] tbl_r_based_ideal sParam)
        {
            string actionName = this.ControllerContext.RouteData.Values["action"].ToString();
            string controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            pv_CustLoadSession();


            try
            {
                if (!GeneralClass.IsValidPermission(db_osf, 304, iStrSessGPID, GeneralClass.Action.Insert, ref iStrRemarks))
                {
                    return this.Json(new { status = false, remarks = iStrRemarks });
                }

                
                if (!validate(sParam, ref iStrRemarks, "add"))
                {
                    return this.Json(new { status = false, remarks = iStrRemarks });
                }

                sParam.is_delete = 0;
                sParam.created_by = iStrSessNRP;
                sParam.created_date = DateTime.Now;
                sParam.modified_by = iStrSessNRP;
                sParam.modified_date = DateTime.Now;
                var returnValue = tbl_r_based_ideal.Insert(db_osf, sParam);
                return Json(new { returnValue.status, returnValue.remarks });
            }
            catch (Exception ex)
            {
                return Json(new { status = false, remarks = ex.Message.ToString() });
            } 

        }


        [HttpGet]
        public JsonResult GetDDUnitModel()
        {
            pv_CustLoadSession();
            try
            {
                var data = db_osf.tbl_r_unit_model.Where(f => f.is_delete == 0 && f.category == "loader").OrderByDescending(f => f.name).ToList();
                return Json(new { data = data, total = data.Count(), status = true, remarks = "Success" });
            }
            catch (Exception ex)
            {
                return Json(new { data = JsonConvert.DeserializeObject("[]"), total = 0, status = false, remarks = ex.Message.ToString() });
            }
        }

        [HttpPost]
        public JsonResult AjaxUpdate([FromBody] tbl_r_based_ideal sParam)
        {
            string actionName = this.ControllerContext.RouteData.Values["action"].ToString();
            string controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            pv_CustLoadSession();

            try
            {
                if (!GeneralClass.IsValidPermission(db_osf, 304, iStrSessGPID, GeneralClass.Action.Edit, ref iStrRemarks))
                {
                    return this.Json(new { status = false, remarks = iStrRemarks });
                }

                sParam.modified_by = iStrSessNRP;
                sParam.modified_date = DateTime.Now;
                var returnValue = tbl_r_based_ideal.Update(db_osf, sParam);
                return Json(new { returnValue.status, returnValue.remarks });
            }
            catch (Exception ex)
            {
                return Json(new { status = false, remarks = ex.Message.ToString() });
            }
        }



        [HttpPost]
        public JsonResult AjaxDelete([FromBody] tbl_r_based_ideal sParam)
        {
            string actionName = this.ControllerContext.RouteData.Values["action"].ToString();
            string controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            pv_CustLoadSession();

            try
            {
                if (!GeneralClass.IsValidPermission(db_osf, 304, iStrSessGPID, GeneralClass.Action.Delete, ref iStrRemarks))
                {
                    return this.Json(new { status = false, remarks = iStrRemarks });
                }
                sParam.modified_by = iStrSessNRP;
                sParam.is_delete = 1;
                sParam.modified_date = DateTime.Now;
                var returnValue = tbl_r_based_ideal.Delete(db_osf, sParam);
                return Json(new { returnValue.status, returnValue.remarks });
            }
            catch (Exception ex)
            {
                return Json(new { status = false, remarks = ex.Message.ToString() });
            }
        }




        private bool validate(tbl_r_based_ideal sParam, ref string sStrREmarks, string action)
        {
            bool iReturn = false;

            if (action == "add")
            {
                if (tbl_r_based_ideal.isExist(db_osf, sParam.id_unit_model))
                    sStrREmarks = "Unit Model sudah terSet Based Ideal!";
                else
                    iReturn = true;
            }
            else
                iReturn = true;
            return iReturn;
        }

    }
}