using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace OSF.Models.OSF
{
     [Table("vw_fleet")]   
    public class vw_fleet
    {
        [Key]
        public string id { get; set; }
        public int? id_unit { get; set; }
        public string? unit_number { get; set; }
        public int? id_model { get; set; }
        public string? name { get; set; }
        public int? id_material { get; set; }
        public int? id_wg { get; set; }
        public int? plan_productivity { get; set; }
        public double? speed { get; set; }
        public double? spotting { get; set; }
        public double? est { get; set; }
        public double? manuverdump { get; set; }
        public int? jarak { get; set; }
        public string? keterangan { get; set; }
        public string? created_by { get; set; }
        public DateTime? created_date { get; set; }
        public string? modified_by { get; set; }
        public DateTime? modified_date { get; set; }
        public string? material_name { get; set; }
        public string? wg_name { get; set; }
    }


}