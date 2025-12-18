using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace OSF.Models.OSF
{
    public class vw_based_ideal
    {
        public int id { get; set; }
        public int id_unit_model { get; set; }
        public string? name { get; set; }
        public double? productivity_hd785 { get; set; }
        public double? loadingtime_hd785 { get; set; }
        public string created_by { get; set; }
        public DateTime? created_date { get; set; }
        public string modified_by { get; set; }
        public DateTime? modified_date { get; set; }
        public int? is_delete { get; set; }
    }
}