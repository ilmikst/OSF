using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using AppLib;

namespace OSF.Models.OSF
{
    [Table("tbl_r_material")]
    public class tbl_r_material
    {
        [Key]
        public int id_material { get; set; }
        public string? material_name { get; set; }
        public double? percentage { get; set; }
        public string? created_by { get; set; }
        public DateTime? created_date { get; set; }
        public string? modified_by { get; set; }
        public DateTime? modified_date { get; set; }
        public int? is_delete { get; set; }



        public static return_value Insert(AppsContext db_osf, tbl_r_material stbl_r_material){
            tbl_r_material itbl_r_material = new tbl_r_material();

            itbl_r_material.id_material = stbl_r_material.id_material;
            itbl_r_material.material_name = stbl_r_material.material_name;
            itbl_r_material.percentage = stbl_r_material.percentage;
            itbl_r_material.created_by = stbl_r_material.created_by;
            itbl_r_material.created_date = stbl_r_material.created_date;
            itbl_r_material.modified_by = stbl_r_material.modified_by;
            itbl_r_material.modified_date = stbl_r_material.modified_date;
            itbl_r_material.is_delete = stbl_r_material.is_delete;

            db_osf.tbl_r_material.Add(itbl_r_material);

            db_osf.SaveChanges();

            return new return_value(){
                status = true, 
                remarks = "Material has been Added!"
            };
        }


        public static return_value Update(AppsContext db_osf, tbl_r_material stbl_r_material){
            var itbl_r_material = db_osf.tbl_r_material.Where(f => f.id_material == stbl_r_material.id_material).FirstOrDefault();

            if (itbl_r_material != null)
            {
                itbl_r_material.material_name = stbl_r_material.material_name;
                itbl_r_material.percentage = stbl_r_material.percentage;
                itbl_r_material.modified_by = stbl_r_material.modified_by;
                itbl_r_material.modified_date = stbl_r_material.modified_date;

                db_osf.SaveChanges();
                return new return_value(){
                    status = true, 
                    remarks = "Material has been Updated!"
                };                
            }else{
                return new return_value(){
                    status = false, 
                    remarks = "Material Unit has not found!"
                };  
            }

        }

        
        public static return_value Delete(AppsContext db_osf, tbl_r_material stbl_r_material){          
            var itbl_r_material = db_osf.tbl_r_material.Where(f => f.id_material == stbl_r_material.id_material).FirstOrDefault();

            if (itbl_r_material != null)
            {
                itbl_r_material.is_delete = stbl_r_material.is_delete;

                db_osf.SaveChanges();
                return new return_value(){
                    status = true, 
                    remarks = "Material has been Deleted!"
                };                
            }else{
                return new return_value(){
                    status = false, 
                    remarks = "Data Material has not found!"
                };  
            }
        }


    }


    
}