using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace OSF.Models.OSF
{
    public class vw_unit_breakdown
    {
        [Key]
        public string UNIT { get; set; }
        public string START_BD { get; set; }
        public string RFU { get; set; }
        public string ESTIMASI { get; set; }
    }
}