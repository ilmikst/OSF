using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace OSF.Models.OSF
{
    [Table("vw_unit")]
    public class vw_unit
    {
        [Key]
        public int id { get; set; }
        public string? unit_number { get; set; }
        public int? is_ready { get; set; }
        public int? id_model { get; set; }
        public int? capacity_bucket { get; set; }
        public int? capacity_vessel { get; set; }
        public string? category { get; set; }
        public int? is_delete { get; set; }
        public string? name { get; set; }
    }
}