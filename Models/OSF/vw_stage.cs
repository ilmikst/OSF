using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace OSF.Models.OSF
{
    [Table("vw_stage")]
    public class vw_stage
    {
        [Key]
        public int Stage { get; set; }
        public string Stage_Desc { get; set; }
    }
}