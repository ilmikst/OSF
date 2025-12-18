using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using AppLib;

namespace OSF.Models.OSF
{
    [Table("tbl_t_setting_operator")]
    public class tbl_t_setting_operator
    {
        [Key]
        public string PID { get; set; }
        public string unit_number { get; set; }
        public string? operator_name { get; set; }
        public int? shift { get; set; }
        public DateTime? tanggal { get; set; }
        public string? created_by { get; set; }
        public DateTime? created_date { get; set; }
        public string? modified_by { get; set; }
        public DateTime? modified_date { get; set; }
        public int is_delete { get; set; }
        

        public static return_value Insert(AppsContext db_osf, List<tbl_t_setting_operator> stbl_t_setting_operator, string sSessNrp){
            
            var today = DateTime.Now;

            foreach (var item in stbl_t_setting_operator)
            {
                tbl_t_setting_operator itbl_t_setting_operator = new tbl_t_setting_operator();

                itbl_t_setting_operator.PID = Guid.NewGuid().ToString();
                itbl_t_setting_operator.unit_number = item.unit_number;
                itbl_t_setting_operator.operator_name = item.operator_name;
                itbl_t_setting_operator.shift = item.shift;
                itbl_t_setting_operator.tanggal = item.tanggal;
                itbl_t_setting_operator.created_by  = sSessNrp;
                itbl_t_setting_operator.created_date  = today;
                itbl_t_setting_operator.modified_by  = sSessNrp;
                itbl_t_setting_operator.modified_date  = today;
                itbl_t_setting_operator.is_delete  = 0;

                db_osf.tbl_t_setting_operator.Add(itbl_t_setting_operator);
                db_osf.SaveChanges();
            }

            return new return_value(){
                status = true, 
                remarks = "Setting Operator has been Inserted!"
            };
        }


    }


    
}