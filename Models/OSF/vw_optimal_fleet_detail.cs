using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using AppLib;


namespace OSF.Models.OSF
{
    [Table("vw_optimal_fleet_detail")]
    public class vw_optimal_fleet_detail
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
        public string? created_date_str { get; set; }
        
    }
}