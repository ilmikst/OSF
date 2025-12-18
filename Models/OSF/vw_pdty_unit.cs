using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using AppLib;

namespace OSF.Models.OSF
{

    [Table("vw_pdty_unit")]
    public class vw_pdty_unit
    {
        [Key]
        public string? Unit { get; set; }
        public Decimal? Pdty_Konv { get; set; }
        public int ALERT { get; set; }
    }
}