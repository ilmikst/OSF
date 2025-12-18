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
using Google.OrTools.LinearSolver;

namespace OSF.Controllers
{
    public class TOptimizeFleetController : Controller
    {
        string iStrSessNRP, iStrSessNama, iStrSessDistrik, iStrSessGPID, iStrRemarks;
        private AppsContext db_osf;
        private static string baseUrls = new LibBaseUrl().getBaseUrl();
        public TOptimizeFleetController(AppsContext ctx_osf)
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

            if (!GeneralClass.IsValidPermission(db_osf, 402, iStrSessGPID, GeneralClass.Action.Read, ref iStrRemarks))
            {
                return RedirectToAction("Index", "Unauthorized");
            }

            var jamKerja = db_osf.tbl_m_jam_kerja.ToList();

            ViewBag.leftmenu = this.loadMenu();
            ViewBag.JmlHd = GetJmlHd();
            ViewBag.JamKerjaShift1 = jamKerja.Where(f => f.shift_code == "S01").Select(f => f.jam_kerja).FirstOrDefault(); 
            ViewBag.JamKerjaShift2 = jamKerja.Where(f => f.shift_code == "S02").Select(f => f.jam_kerja).FirstOrDefault(); 
            ViewBag.JamKerjaShift3 = jamKerja.Where(f => f.shift_code == "S03").Select(f => f.jam_kerja).FirstOrDefault(); 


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
                var data = db_osf.cufn_generateFleet.FromSqlRaw("SELECT * FROM [DBO].[cufn_generateFleet] ()").AsQueryable();

                return Json(data.ToDataSourceResult(req));
            }
            catch (Exception ex)
            {
                return Json(new { status = false, Total = 0, Data = JsonConvert.DeserializeObject("[]"), remarks = ex.Message.ToString() });
            }
        }


        private int GetJmlHd()
        {
            string actionName = this.ControllerContext.RouteData.Values["action"].ToString();
            string controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            pv_CustLoadSession();

            try
            {            
                var data = db_osf.cufn_generateFleet.FromSqlRaw("SELECT * FROM [DBO].[cufn_generateFleet] ()").ToList().Select(f => Convert.ToInt32(f.suggest_jml_hd785)).Sum();

                return data;
            }
            catch (Exception ex)
            {
                return 0;
            }

        }

        
        [HttpPost]
        public JsonResult Optimization([FromBody] Optimization data)
        {
            Solver solver = Solver.CreateSolver("SCIP");
            if (solver is null)
            {
                return Json(new { status = false, remarks = "Gagal Konek Ke OR TOOLS!" });
            }

            var result = new List<Optimize>();
            double esttotalproduksi = 0;

            for (int i = 0; i < data.loaders.Length; i++)
            {
                result.Add(new Optimize
                {
                    loaders = data.loaders[i],
                    planprodyloader = data.planprodyloader[i],
                    prody785 = data.prody785[i],
                    suggestjml785 = data.suggestjml785[i],
                });
                esttotalproduksi += data.planprodyloader[i];
            }

            var x = new List<Variable>();
            var z = new List<double>();
            var p = new List<double>();

            
            for (int i = 0; i < data.loaders.Length; i++)
            {
                x.Add(solver.MakeIntVar(0, data.suggestjml785[i], $"x{i + 1}"));
                z.Add(data.planprodyloader[i]);
                p.Add(data.prody785[i]);
            }


            //FLEET PRIORITY
            for (int i = 0; i < data.loaders.Length; i++)
            {
                solver.Add(p[i] * x[i] <= 1.1 * z[i]);
                if (data.fleetpriority[i] == true)
                {
                    solver.Add(x[i] >= 2);
                }
                else
                {
                    solver.Add(x[i] >= 0);
                }
            }


            solver.Add(x.ToArray().Sum() <= data.hd785rfu);

            var objective = solver.Objective();
            for (int i = 0; i < data.loaders.Length; i++)
            {
                objective.SetCoefficient(x[i], p[i]);
            }

            //FUNGSI TUJUAN 
            objective.SetMaximization();
            Solver.ResultStatus resultStatus = solver.Solve();

            if (resultStatus != Solver.ResultStatus.OPTIMAL)
            {
                return Json(new { status = false, remarks = "No Solution!" });
            }

            var xValues = new List<double>();
            List<ReturnOptimize> returnOptimize = new List<ReturnOptimize>();
            for (int i = 0; i < data.loaders.Length; i++)
            {
                returnOptimize.Add(new ReturnOptimize(){
                    loaders = data.loaders[i],
                    optimalHd = Convert.ToInt32(x[i].SolutionValue())
                });
                //xValues.Add(x[i].SolutionValue());
            }

            return Json(new { status = true, remarks = "Success", optimized = returnOptimize });
        }



        [HttpPost]
        public JsonResult AjaxSave([FromBody] List<tbl_t_optimal_fleet> stbl_t_optimal_fleet)
        {
            string actionName = this.ControllerContext.RouteData.Values["action"].ToString();
            string controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            pv_CustLoadSession();


            try
            {
                if (!GeneralClass.IsValidPermission(db_osf, 402, iStrSessGPID, GeneralClass.Action.Insert, ref iStrRemarks))
                {
                    return this.Json(new { status = false, remarks = iStrRemarks });
                }

                var iSessNrp = iStrSessNRP;
                var returnValue = tbl_t_optimal_fleet.Save(db_osf, stbl_t_optimal_fleet, iSessNrp);
                return Json(new { returnValue.status, returnValue.remarks });
            }
            catch (Exception ex)
            {
                return Json(new { status = false, remarks = ex.Message.ToString() });
            } 

        }

        


    }
}