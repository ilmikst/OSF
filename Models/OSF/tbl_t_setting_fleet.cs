using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using AppLib;

namespace OSF.Models.OSF
{

    [Table("tbl_t_setting_fleet")]
    public class tbl_t_setting_fleet
    {
        [Key]
        public string PID { get; set; }
        public string? loader { get; set; }
        public string hauler { get; set; }
        public DateTime? tanggal { get; set; }
        public string? created_by { get; set; }
        public string? modified_by { get; set; }
        public DateTime? modified_date { get; set; }
        public int? is_deleted { get; set; }
        public string? status { get; set; }


        public static return_value Update(AppsContext db_osf, tbl_t_setting_fleet stbl_t_setting_fleet){          
            var itbl_t_setting_fleet = db_osf.tbl_t_setting_fleet.Where(f => f.hauler == stbl_t_setting_fleet.hauler).FirstOrDefault();

            if (itbl_t_setting_fleet != null)
            {
                switch(stbl_t_setting_fleet.status)
                {
                    case "UNIT BREAKDOWN":
                        itbl_t_setting_fleet.status = "BREAKDOWN";
                        itbl_t_setting_fleet.loader = null;
                        break;
                    case "UNIT STANDBY":
                        itbl_t_setting_fleet.status = "STANDBY";
                        itbl_t_setting_fleet.loader = null;
                        break;
                    default:
                        itbl_t_setting_fleet.status = "RUNNING";
                        itbl_t_setting_fleet.loader = stbl_t_setting_fleet.loader;
                        break;    
                }
                itbl_t_setting_fleet.modified_by = stbl_t_setting_fleet.modified_by;
                itbl_t_setting_fleet.modified_date = stbl_t_setting_fleet.modified_date;

                db_osf.SaveChanges();

                return new return_value(){
                    status = true, 
                    remarks = "Unit has been Updated!"
                };                
            }else{
                return new return_value(){
                    status = false, 
                    remarks = "Data Unit has not found!"
                };  
            }
        }

    }
}