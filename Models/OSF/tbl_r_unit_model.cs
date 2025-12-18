using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using AppLib;

namespace OSF.Models.OSF
{
    [Table("tbl_r_unit_model")]
    public class tbl_r_unit_model
    {

        [Key]
        public int id { get; set; }
        public string name { get; set; }
        public int? capacity_vessel { get; set; }
        public int? capacity_bucket { get; set; }
        public string? category { get; set; }
        public string? created_by { get; set; }
        public DateTime? created_date { get; set; }
        public string? modified_by { get; set; }
        public DateTime? modified_date { get; set; }
        public int? is_delete { get; set; }


        public static return_value Insert(AppsContext db_osf, tbl_r_unit_model stbl_r_unit_model){
            tbl_r_unit_model itbl_r_unit_model = new tbl_r_unit_model();

            itbl_r_unit_model.name = stbl_r_unit_model.name;
            itbl_r_unit_model.capacity_vessel = stbl_r_unit_model.capacity_vessel;
            itbl_r_unit_model.capacity_bucket = stbl_r_unit_model.capacity_bucket;
            itbl_r_unit_model.category = stbl_r_unit_model.category;
            itbl_r_unit_model.created_by = stbl_r_unit_model.created_by;
            itbl_r_unit_model.created_date = stbl_r_unit_model.created_date;
            itbl_r_unit_model.modified_by = stbl_r_unit_model.modified_by;
            itbl_r_unit_model.modified_date = stbl_r_unit_model.modified_date;
            itbl_r_unit_model.is_delete = stbl_r_unit_model.is_delete;

            db_osf.tbl_r_unit_model.Add(itbl_r_unit_model);

            db_osf.SaveChanges();

            return new return_value(){
                status = true, 
                remarks = "Unit Model has been Added!"
            };
        }


        public static return_value Update(AppsContext db_osf, tbl_r_unit_model stbl_r_unit_model){
            var itbl_r_unit_model = db_osf.tbl_r_unit_model.Where(f => f.id == stbl_r_unit_model.id).FirstOrDefault();

            if (itbl_r_unit_model != null)
            {
                itbl_r_unit_model.name = stbl_r_unit_model.name;
                itbl_r_unit_model.capacity_vessel = stbl_r_unit_model.capacity_vessel;
                itbl_r_unit_model.capacity_bucket = stbl_r_unit_model.capacity_bucket;
                itbl_r_unit_model.category = stbl_r_unit_model.category;
                itbl_r_unit_model.modified_by = stbl_r_unit_model.modified_by;
                itbl_r_unit_model.modified_date = stbl_r_unit_model.modified_date;

                db_osf.SaveChanges();
                return new return_value(){
                    status = true, 
                    remarks = "Unit Model has been Updated!"
                };                
            }else{
                return new return_value(){
                    status = false, 
                    remarks = "Unit Model Unit has not found!"
                };  
            }

        }



        public static return_value Delete(AppsContext db_osf, tbl_r_unit_model stbl_r_unit_model){          
            var itbl_r_unit_model = db_osf.tbl_r_unit_model.Where(f => f.id == stbl_r_unit_model.id).FirstOrDefault();

            if (itbl_r_unit_model != null)
            {
                itbl_r_unit_model.is_delete = stbl_r_unit_model.is_delete;

                db_osf.SaveChanges();
                return new return_value(){
                    status = true, 
                    remarks = "Unit Model has been Deleted!"
                };                
            }else{
                return new return_value(){
                    status = false, 
                    remarks = "Data Unit Model has not found!"
                };  
            }
        }


    }


    
}