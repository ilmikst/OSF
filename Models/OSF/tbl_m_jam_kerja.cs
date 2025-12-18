using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using AppLib;

namespace OSF.Models.OSF
{

    [Table("tbl_m_jam_kerja")]
    public class tbl_m_jam_kerja
    {
        [Key]
        public string shift_code { get; set; }
        public string? shift_desc { get; set; }
        public double? jam_kerja { get; set; }
    }
}