using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using AppLib;


namespace OSF.Models.OSF
{
    [Table("tbl_r_working_geometry")]
    public class tbl_r_working_geometry
    {
        [Key]
        public int id { get; set; }
        public string? name { get; set; }
        public string? created_by { get; set; }
        public DateTime? created_date { get; set; }
        public string? modified_by { get; set; }
        public DateTime? modified_date { get; set; }
        public int? is_delete { get; set; }


        public static return_value Insert(AppsContext db_osf, tbl_r_working_geometry stbl_r_working_geometry){
            tbl_r_working_geometry itbl_r_working_geometry = new tbl_r_working_geometry();

            itbl_r_working_geometry.name = stbl_r_working_geometry.name;
            itbl_r_working_geometry.created_by = stbl_r_working_geometry.created_by;
            itbl_r_working_geometry.created_date = stbl_r_working_geometry.created_date;
            itbl_r_working_geometry.modified_by = stbl_r_working_geometry.modified_by;
            itbl_r_working_geometry.modified_date = stbl_r_working_geometry.modified_date;
            itbl_r_working_geometry.is_delete = stbl_r_working_geometry.is_delete;

            db_osf.tbl_r_working_geometry.Add(itbl_r_working_geometry);

            db_osf.SaveChanges();

            return new return_value(){
                status = true, 
                remarks = "Working Geometry has been Added!"
            };
        }


        public static return_value Update(AppsContext db_osf, tbl_r_working_geometry stbl_r_working_geometry){
            var itbl_r_working_geometry = db_osf.tbl_r_working_geometry.Where(f => f.id == stbl_r_working_geometry.id).FirstOrDefault();

            if (itbl_r_working_geometry != null)
            {
                itbl_r_working_geometry.name = stbl_r_working_geometry.name;
                itbl_r_working_geometry.modified_by = stbl_r_working_geometry.modified_by;
                itbl_r_working_geometry.modified_date = stbl_r_working_geometry.modified_date;

                db_osf.SaveChanges();
                return new return_value(){
                    status = true, 
                    remarks = "Working Geometry has been Updated!"
                };                
            }else{
                return new return_value(){
                    status = false, 
                    remarks = "Working Geometry Unit has not found!"
                };  
            }

        }

        
        public static return_value Delete(AppsContext db_osf, tbl_r_working_geometry stbl_r_working_geometry){          
            var itbl_r_working_geometry = db_osf.tbl_r_working_geometry.Where(f => f.id == stbl_r_working_geometry.id).FirstOrDefault();

            if (itbl_r_working_geometry != null)
            {
                itbl_r_working_geometry.is_delete = stbl_r_working_geometry.is_delete;

                db_osf.SaveChanges();
                return new return_value(){
                    status = true, 
                    remarks = "Working Geometry has been Deleted!"
                };                
            }else{
                return new return_value(){
                    status = false, 
                    remarks = "Data Working Geometry has not found!"
                };  
            }
        }



    }
}