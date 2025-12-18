using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using AppLib;

namespace OSF.Models.OSF
{

    [Table("tbl_r_history_setting_fleet")]
    public class tbl_r_history_setting_fleet
    {
        [Key]
        public string PID { get; set; }
        public string? PID_setting_fleet { get; set; }
        public string? loader { get; set; }
        public string hauler { get; set; }
        public DateTime? tanggal { get; set; }
        public string? created_by { get; set; }
        public string? modified_by { get; set; }
        public DateTime? modified_date { get; set; }
        public int? is_deleted { get; set; }
        public string? status { get; set; }
        public DateTime tanggal_dumping { get; set; }
        

        public static return_value Update(AppsContext db_osf, List<tbl_r_history_setting_fleet> stbl_r_history_setting_fleet, string sSessNrp){          
            var today = DateTime.Now;

            foreach (var item in stbl_r_history_setting_fleet)
            {
                var itbl_t_optimal_fleet = db_osf.tbl_r_history_setting_fleet.Where(f => f.tanggal_dumping.Year == item.tanggal_dumping.Year &&
                                                                                            f.tanggal_dumping.Month == item.tanggal_dumping.Month &&
                                                                                            f.tanggal_dumping.Day == item.tanggal_dumping.Day &&
                                                                                            f.tanggal_dumping.Hour == item.tanggal_dumping.Hour
                                                                                            ).FirstOrDefault();

                db_osf.Remove(itbl_t_optimal_fleet);
                db_osf.SaveChanges();
            }


            foreach (var item in stbl_r_history_setting_fleet)
            {
                tbl_r_history_setting_fleet itbl_r_history_setting_fleet = new tbl_r_history_setting_fleet();
                
                itbl_r_history_setting_fleet.PID = Guid.NewGuid().ToString();
                itbl_r_history_setting_fleet.PID_setting_fleet = null;
                itbl_r_history_setting_fleet.hauler = item.hauler;
                itbl_r_history_setting_fleet.tanggal = null;
                itbl_r_history_setting_fleet.created_by = sSessNrp;
                itbl_r_history_setting_fleet.modified_by = sSessNrp;
                itbl_r_history_setting_fleet.modified_date = today;
                itbl_r_history_setting_fleet.is_deleted = 0;
                itbl_r_history_setting_fleet.tanggal_dumping = item.tanggal_dumping;
                switch(item.loader)
                {
                    case "UNIT BREAKDOWN":
                        itbl_r_history_setting_fleet.status = "BREAKDOWN";
                        itbl_r_history_setting_fleet.loader = null;
                        break;
                    case "UNIT STANDBY":
                        itbl_r_history_setting_fleet.status = "STANDBY";
                        itbl_r_history_setting_fleet.loader = null;
                        break;
                    default:
                        itbl_r_history_setting_fleet.status = "RUNNING";
                        itbl_r_history_setting_fleet.loader = item.loader;
                        break;    
                }

                db_osf.tbl_r_history_setting_fleet.Add(itbl_r_history_setting_fleet);
                db_osf.SaveChanges();
            }

            return new return_value(){
                status = true, 
                remarks = "Data Setting Fleet has been Updated!"
            };  
            
        }

    }
}