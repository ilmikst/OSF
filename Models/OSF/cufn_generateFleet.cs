using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace OSF.Models.OSF
{
    [Table("cufn_generateFleet")]
    public class cufn_generateFleet
    {
        [Key]
        public string id { get; set; }
        public int? id_unit { get; set; }
        public string? unit_number { get; set; }
        public int? id_model { get; set; }
        public string? name { get; set; }
        public int? id_material { get; set; }
        public string? material_name { get; set; }
        public double? material_percentage { get; set; }
        public int? id_wg { get; set; }
        public string? wg_name { get; set; }
        public int? plan_productivity { get; set; }
        public double? speed { get; set; }
        public double? spotting { get; set; }
        public double? est { get; set; }
        public double? manuverdump { get; set; }
        public int? jarak { get; set; }
        public string? keterangan { get; set; }
        public int? capacity_vessel_hd785 { get; set; }
        public int? capacity_vessel_hd465 { get; set; }
        public double? productivity_hd785 { get; set; }
        public double? loadingtime_hd785 { get; set; }
        public double? pdty_adj { get; set; }
        public double? loading_time { get; set; }
        public double? pdty_actual_hd785 { get; set; }
        public double? pdty_adj_hd785 { get; set; }
        public int? suggest_jml_hd785 { get; set; }
        public double? suggest_pdty { get; set; }
        public double? suggest_mf { get; set; }
        public int? optimal_jml_hd785 { get; set; }
        public double? optimal_pdty { get; set; }
        public double? optimal_mf { get; set; }
    }
}