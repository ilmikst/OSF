using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using AppLib;

namespace OSF.Models.OSF
{

    [Table("tbl_t_optimal_fleet")]
    public class tbl_t_optimal_fleet
    {
        [Key]
        public string id { get; set; }
        public bool? fleet_priority { get; set; }
        public string unit_number { get; set; }
        public int? jarak { get; set; }
        public double? speed { get; set; }
        public string material_name { get; set; }
        public string wg_name { get; set; }
        public double? plan_productivity { get; set; }
        public double? pdty_adj { get; set; }
        public double? pdty_actual_hd785 { get; set; }
        public double? suggest_mf { get; set; }
        public double? suggest_pdty { get; set; }
        public int? suggest_jml_hd785 { get; set; }
        public int? optimal_jml_hd785 { get; set; }
        public double? optimal_pdty { get; set; }
        public double? optimal_mf { get; set; }
        public int? actual_hd { get; set; }
        public string created_by { get; set; }
        public DateTime? created_date { get; set; }
        public string modified_by { get; set; }
        public DateTime? modified_date { get; set; }
        public int? is_delete { get; set; }
        public string? keterangan { get; set; }


        public static return_value Save(AppsContext db_osf, List<tbl_t_optimal_fleet> stbl_t_optimal_fleet, string sSessNrp){
            
            var today = DateTime.Now;

            foreach (var item in stbl_t_optimal_fleet)
            {
                tbl_t_optimal_fleet itbl_t_optimal_fleet = new tbl_t_optimal_fleet();

                itbl_t_optimal_fleet.id = Guid.NewGuid().ToString();
                itbl_t_optimal_fleet.fleet_priority = item.fleet_priority;
                itbl_t_optimal_fleet.unit_number = item.unit_number;
                itbl_t_optimal_fleet.jarak = item.jarak;
                itbl_t_optimal_fleet.speed = item.speed;
                itbl_t_optimal_fleet.material_name = item.material_name;
                itbl_t_optimal_fleet.wg_name = item.wg_name;
                itbl_t_optimal_fleet.plan_productivity = item.plan_productivity;
                itbl_t_optimal_fleet.pdty_adj = item.pdty_adj;
                itbl_t_optimal_fleet.pdty_actual_hd785 = item.pdty_actual_hd785;
                itbl_t_optimal_fleet.suggest_mf = item.suggest_mf;
                itbl_t_optimal_fleet.suggest_pdty = item.suggest_pdty;
                itbl_t_optimal_fleet.suggest_jml_hd785 = item.suggest_jml_hd785;
                itbl_t_optimal_fleet.optimal_jml_hd785 = item.optimal_jml_hd785;
                itbl_t_optimal_fleet.optimal_pdty = item.optimal_pdty;
                itbl_t_optimal_fleet.optimal_mf = item.optimal_mf;
                itbl_t_optimal_fleet.actual_hd = item.actual_hd;
                itbl_t_optimal_fleet.created_by  = sSessNrp;
                itbl_t_optimal_fleet.created_date  = today;
                itbl_t_optimal_fleet.modified_by  = sSessNrp;
                itbl_t_optimal_fleet.modified_date  = today;
                itbl_t_optimal_fleet.is_delete  = 0;
                itbl_t_optimal_fleet.keterangan = item.keterangan;


                db_osf.tbl_t_optimal_fleet.Add(itbl_t_optimal_fleet);
                db_osf.SaveChanges();
            }

            return new return_value(){
                status = true, 
                remarks = "Fleet has been saved!"
            };
        }

        

        public static return_value Update(AppsContext db_osf, tbl_t_optimal_fleet stbl_t_optimal_fleet){
            var itbl_t_optimal_fleet = db_osf.tbl_t_optimal_fleet.Where(f => f.id == stbl_t_optimal_fleet.id).FirstOrDefault();

            if (itbl_t_optimal_fleet != null)
            {
                itbl_t_optimal_fleet.actual_hd = stbl_t_optimal_fleet.actual_hd;
                itbl_t_optimal_fleet.modified_by = stbl_t_optimal_fleet.modified_by;
                itbl_t_optimal_fleet.modified_date = stbl_t_optimal_fleet.modified_date;

                db_osf.SaveChanges();
                return new return_value(){
                    status = true, 
                    remarks = "Actual unit has been updated!"
                };                
            }else{
                return new return_value(){
                    status = false, 
                    remarks = "Data Fleet has not found!"
                };  
            }


        }


        public static return_value Delete(AppsContext db_osf, vw_optimal_fleet svw_optimal_fleet){          
            var ivw_optimal_fleet_detail = db_osf.vw_optimal_fleet_detail.Where(f => f.created_date_str == svw_optimal_fleet.created_date_str).ToList();

            
            foreach (var item in ivw_optimal_fleet_detail)
            {
                var itbl_t_optimal_fleet = db_osf.tbl_t_optimal_fleet.Where(f => f.id == item.id).FirstOrDefault();

                itbl_t_optimal_fleet.is_delete = 1;

                itbl_t_optimal_fleet.modified_by = item.created_by;
                itbl_t_optimal_fleet.modified_date = item.created_date;

                db_osf.SaveChanges();
            }

            return new return_value(){
                    status = true, 
                    remarks = "Fleet has been Deleted!"
                };  
        }


    }

    
}