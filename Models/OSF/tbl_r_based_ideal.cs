using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using AppLib;
namespace OSF.Models.OSF
{
    public class tbl_r_based_ideal
    {
        public int id { get; set; }
        public int? id_unit_model { get; set; }
        public double? productivity_hd785 { get; set; }
        public double? loadingtime_hd785 { get; set; }
        public string? created_by { get; set; }
        public DateTime? created_date { get; set; }
        public string? modified_by { get; set; }
        public DateTime? modified_date { get; set; }
        public int? is_delete { get; set; }


        public static return_value Insert(AppsContext db_osf, tbl_r_based_ideal stbl_r_based_ideal){
            tbl_r_based_ideal itbl_r_based_ideal = new tbl_r_based_ideal();

            itbl_r_based_ideal.id_unit_model = stbl_r_based_ideal.id_unit_model;
            itbl_r_based_ideal.productivity_hd785 = stbl_r_based_ideal.productivity_hd785;
            itbl_r_based_ideal.loadingtime_hd785 = stbl_r_based_ideal.loadingtime_hd785;
            itbl_r_based_ideal.created_by = stbl_r_based_ideal.created_by;
            itbl_r_based_ideal.created_date = stbl_r_based_ideal.created_date;
            itbl_r_based_ideal.modified_by = stbl_r_based_ideal.modified_by;
            itbl_r_based_ideal.modified_date = stbl_r_based_ideal.modified_date;
            itbl_r_based_ideal.is_delete = stbl_r_based_ideal.is_delete;

            db_osf.tbl_r_based_ideal.Add(itbl_r_based_ideal);

            db_osf.SaveChanges();

            return new return_value(){
                status = true, 
                remarks = "Based Ideal has been Added!"
            };
        }


        public static return_value Update(AppsContext db_osf, tbl_r_based_ideal stbl_r_based_ideal){
            var itbl_r_based_ideal = db_osf.tbl_r_based_ideal.Where(f => f.id == stbl_r_based_ideal.id).FirstOrDefault();

            if (itbl_r_based_ideal != null)
            {
                itbl_r_based_ideal.productivity_hd785 = stbl_r_based_ideal.productivity_hd785;
                itbl_r_based_ideal.loadingtime_hd785 = stbl_r_based_ideal.loadingtime_hd785;
                itbl_r_based_ideal.modified_by = stbl_r_based_ideal.modified_by;
                itbl_r_based_ideal.modified_date = stbl_r_based_ideal.modified_date;

                db_osf.SaveChanges();
                return new return_value(){
                    status = true, 
                    remarks = "Based Ideal has been Updated!"
                };                
            }else{
                return new return_value(){
                    status = false, 
                    remarks = "Based Ideal Unit has not found!"
                };  
            }

        }

        
        public static return_value Delete(AppsContext db_osf, tbl_r_based_ideal stbl_r_based_ideal){          
            var itbl_r_based_ideal = db_osf.tbl_r_based_ideal.Where(f => f.id == stbl_r_based_ideal.id).FirstOrDefault();

            if (itbl_r_based_ideal != null)
            {
                itbl_r_based_ideal.is_delete = stbl_r_based_ideal.is_delete;

                db_osf.SaveChanges();
                return new return_value(){
                    status = true, 
                    remarks = "Based Ideal has been Deleted!"
                };                
            }else{
                return new return_value(){
                    status = false, 
                    remarks = "Data Based Ideal has not found!"
                };  
            }
        }



        public static bool isExist(AppsContext db_osf, int? sid_unit_model)
        {            
            return db_osf.tbl_r_based_ideal.Where(f => f.id_unit_model == sid_unit_model && f.is_delete == 0).Count() == 0 ? false : true;
        }


    }
}