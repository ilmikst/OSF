using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace OSF.Models.OSF
{
    [Table("vw_unit_stb")]
    public class vw_unit_stb
    {
        [Key]
        public string UnitEqNum { get; set; }
    }
}