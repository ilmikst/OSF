using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using AppLib;

namespace OSF.Models.OSF
{
    [Table("tbl_m_unit")]
    public class tbl_m_unit
    {
        [Key]
        public int id { get; set; }
        public int? id_model { get; set; }
        public string? unit_number { get; set; }
        public int? is_ready { get; set; }
        public string? created_by { get; set; }
        public DateTime? created_date { get; set; }
        public string? modified_by { get; set; }
        public DateTime? modified_date { get; set; }
        public int? is_delete { get; set; }


        public static return_value Insert(AppsContext db_osf, tbl_m_unit stbl_m_unit){
            tbl_m_unit itbl_m_unit = new tbl_m_unit();

            itbl_m_unit.id_model = stbl_m_unit.id_model;
            itbl_m_unit.unit_number = stbl_m_unit.unit_number;
            itbl_m_unit.is_ready = stbl_m_unit.is_ready;
            itbl_m_unit.created_by = stbl_m_unit.created_by;
            itbl_m_unit.created_date = stbl_m_unit.created_date;
            itbl_m_unit.modified_by = stbl_m_unit.modified_by;
            itbl_m_unit.modified_date = stbl_m_unit.modified_date;
            itbl_m_unit.is_delete = stbl_m_unit.is_delete;

            db_osf.tbl_m_unit.Add(itbl_m_unit);

            db_osf.SaveChanges();

            return new return_value(){
                status = true, 
                remarks = "Unit has been Added!"
            };
        }


        public static return_value Update(AppsContext db_osf, tbl_m_unit stbl_m_unit){
            // tbl_m_unit itbl_m_unit = new tbl_m_unit();
            var itbl_m_unit = db_osf.tbl_m_unit.Where(f => f.id == stbl_m_unit.id).FirstOrDefault();

            if (itbl_m_unit != null)
            {
                itbl_m_unit.id_model = stbl_m_unit.id_model;
                itbl_m_unit.unit_number = stbl_m_unit.unit_number;
                itbl_m_unit.modified_by = stbl_m_unit.modified_by;
                itbl_m_unit.modified_date = stbl_m_unit.modified_date;

                db_osf.SaveChanges();
                return new return_value(){
                    status = true, 
                    remarks = "Unit has been Updated!"
                };                
            }else{
                return new return_value(){
                    status = false, 
                    remarks = "Data Unit has not found!"
                };  
            }


        }


        public static return_value Delete(AppsContext db_osf, tbl_m_unit stbl_m_unit){          
            var itbl_m_unit = db_osf.tbl_m_unit.Where(f => f.id == stbl_m_unit.id).FirstOrDefault();

            if (itbl_m_unit != null)
            {
                itbl_m_unit.is_delete = stbl_m_unit.is_delete;

                db_osf.SaveChanges();
                return new return_value(){
                    status = true, 
                    remarks = "Unit has been Deleted!"
                };                
            }else{
                return new return_value(){
                    status = false, 
                    remarks = "Data Unit has not found!"
                };  
            }
        }


        public static return_value SetRfu(AppsContext db_osf, tbl_m_unit stbl_m_unit){
            // tbl_m_unit itbl_m_unit = new tbl_m_unit();
            var itbl_m_unit = db_osf.tbl_m_unit.Where(f => f.id == stbl_m_unit.id).FirstOrDefault();

            if (itbl_m_unit != null)
            {
                itbl_m_unit.is_ready = stbl_m_unit.is_ready;
                itbl_m_unit.modified_by = stbl_m_unit.modified_by;
                itbl_m_unit.modified_date = stbl_m_unit.modified_date;

                db_osf.SaveChanges();
                return new return_value(){
                    status = true, 
                    remarks = "Unit set to RFU !"
                };                
            }else{
                return new return_value(){
                    status = false, 
                    remarks = "Data Unit has not found!"
                };  
            }

        }


        public static return_value SetService(AppsContext db_osf, tbl_m_unit stbl_m_unit){
            // tbl_m_unit itbl_m_unit = new tbl_m_unit();
            var itbl_m_unit = db_osf.tbl_m_unit.Where(f => f.id == stbl_m_unit.id).FirstOrDefault();

            if (itbl_m_unit != null)
            {
                itbl_m_unit.is_ready = stbl_m_unit.is_ready;
                itbl_m_unit.modified_by = stbl_m_unit.modified_by;
                itbl_m_unit.modified_date = stbl_m_unit.modified_date;

                db_osf.SaveChanges();
                return new return_value(){
                    status = true, 
                    remarks = "Unit set to Service !"
                };                
            }else{
                return new return_value(){
                    status = false, 
                    remarks = "Data Unit has not found!"
                };  
            }

        }



    }
    
}