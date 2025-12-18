using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace OSF.Models.OSF
{
    [Table("vw_ewacs_unit")]
    public class vw_ewacs_unit
    {
        [Key]
        public string UnitEqNum { get; set; }
        public string? UnitEgi { get; set; }
        public string? UnitEqClass { get; set; }
        public string? unitstatus { get; set; }
    }
}