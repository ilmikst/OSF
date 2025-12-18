using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace OSF.Models.OSF
{
    [Table("vw_setting_operator")]
    public class vw_setting_operator
    {
        [Key]
        public DateTime? tanggal { get; set; }
        public int? shift { get; set; }
    }
}