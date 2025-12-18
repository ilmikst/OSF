using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace OSF.Models.OSF
{
    [Table("vw_dwh_district")]
    public class vw_dwh_district
    {
        [Key]
        public string? DSTRCT_CODE { get; set; }
    }
}