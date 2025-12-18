using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using AppLib;

namespace OSF.Models.OSF
{

    [Table("tbl_t_fleet")]
    public class tbl_t_fleet
    {
        [Key]
        public string id { get; set; }
        public int? id_unit { get; set; }
        public int? id_wg { get; set; }
        public int? id_material { get; set; }
        public int? plan_productivity { get; set; }
        public double? speed { get; set; }
        public double? spotting { get; set; }
        public double? est { get; set; }
        public double? manuverdump { get; set; }
        public int? jarak { get; set; }
        public string? keterangan { get; set; }
        public string? created_by { get; set; }
        public DateTime? created_date { get; set; }
        public string? modified_by { get; set; }
        public DateTime? modified_date { get; set; }


        public static return_value Update(AppsContext db_osf, tbl_t_fleet stbl_t_fleet)
        {
            var itbl_update = db_osf.tbl_t_fleet.Where(f => f.id == stbl_t_fleet.id).FirstOrDefault();

            if (itbl_update != null)
            {
                itbl_update.id_material = stbl_t_fleet.id_material;
                itbl_update.id_wg = stbl_t_fleet.id_wg;
                itbl_update.plan_productivity = stbl_t_fleet.plan_productivity;
                itbl_update.jarak = stbl_t_fleet.jarak;
                itbl_update.speed = stbl_t_fleet.speed;
                itbl_update.keterangan = stbl_t_fleet.keterangan;
                itbl_update.modified_by = stbl_t_fleet.modified_by;
                itbl_update.modified_date = stbl_t_fleet.modified_date;

                db_osf.SaveChanges();
                return new return_value()
                {
                    status = true,
                    remarks = "Fleet has been Updated!"
                };
            }
            else
            {
                tbl_t_fleet itbl_insert = new tbl_t_fleet();

                itbl_insert.id = Guid.NewGuid().ToString();
                itbl_insert.id_unit = stbl_t_fleet.id_unit;
                itbl_insert.id_material = stbl_t_fleet.id_material;
                itbl_insert.id_wg = stbl_t_fleet.id_wg;
                itbl_insert.plan_productivity = stbl_t_fleet.plan_productivity;
                itbl_insert.jarak = stbl_t_fleet.jarak;
                itbl_insert.speed = stbl_t_fleet.speed;
                itbl_insert.keterangan = stbl_t_fleet.keterangan;
                itbl_insert.created_by = stbl_t_fleet.created_by;
                itbl_insert.created_date = stbl_t_fleet.created_date;
                itbl_insert.modified_by = stbl_t_fleet.modified_by;
                itbl_insert.modified_date = stbl_t_fleet.modified_date;

                db_osf.tbl_t_fleet.Add(itbl_insert);
                db_osf.SaveChanges();
                return new return_value()
                {
                    status = true,
                    remarks = "Fleet Has been added!"
                };
            }
        }
    }
}