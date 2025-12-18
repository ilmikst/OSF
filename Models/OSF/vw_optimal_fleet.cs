using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace OSF.Models.OSF
{

    [Table("vw_optimal_fleet")]
    public class vw_optimal_fleet
    {
        [Key]
        public string pid { get; set; }
        public string created_by { get; set; }
        public string created_by_name { get; set; }
        public string dept_code { get; set; }
        public string dept_desc { get; set; }
        public DateTime? created_date { get; set; }
        public string created_date_str { get; set; }
    }


}