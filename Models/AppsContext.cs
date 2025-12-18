using System;
using Microsoft.EntityFrameworkCore;
using AppLib;
using OSF.Models.OSF;

namespace OSF.Models
{
    public class AppsContext : DbContext
    {
        public AppsContext()
        {
        }
        public AppsContext(DbContextOptions<AppsContext> options) : base(options)
        {
            Database.SetCommandTimeout((int)TimeSpan.FromMinutes(5).TotalSeconds);
        }

        #region APPS SETTING

        public DbSet<tbl_m_user> tbl_m_user { get; set; }
        public DbSet<tbl_r_profile> tbl_r_profile { get; set; }
        public DbSet<vw_apps_user_profile> vw_apps_user_profile { get; set; }
        public DbSet<vw_menu> vw_menu { get; set; }
        public DbSet<vw_menuCrossGPID> vw_menuCrossGPID { get; set; }

        #endregion

        public DbSet<vw_dwh_employee> vw_dwh_employee { get; set; }
        public DbSet<vw_dwh_district> vw_dwh_district { get; set; }

        public DbSet<tbl_m_unit> tbl_m_unit { get; set; }
        public DbSet<vw_unit> vw_unit { get; set; }
        public DbSet<tbl_r_unit_model> tbl_r_unit_model { get; set; }
        public DbSet<vw_fleet> vw_fleet { get; set; }
        public DbSet<tbl_r_material> tbl_r_material { get; set; }
        public DbSet<tbl_r_working_geometry> tbl_r_working_geometry { get; set; }
        public DbSet<tbl_t_fleet> tbl_t_fleet { get; set; }
        public DbSet<cufn_generateFleet> cufn_generateFleet { get; set; }
        public DbSet<tbl_t_optimal_fleet> tbl_t_optimal_fleet { get; set; }
        public DbSet<tbl_m_jam_kerja> tbl_m_jam_kerja { get; set; }
        public DbSet<vw_optimal_fleet> vw_optimal_fleet { get; set; }
        public DbSet<vw_optimal_fleet_detail> vw_optimal_fleet_detail { get; set; }
        public DbSet<vw_based_ideal> vw_based_ideal { get; set; }
        public DbSet<tbl_r_based_ideal> tbl_r_based_ideal { get; set; }
        public DbSet<vw_stage> vw_stage { get; set; }
        public DbSet<cufn_reportPlanActual> cufn_reportPlanActual { get; set; }
        public DbSet<vw_ewacs_unit> vw_ewacs_unit { get; set; }
        public DbSet<tbl_t_setting_fleet> tbl_t_setting_fleet { get; set; }
        public DbSet<vw_unit_stb> vw_unit_stb { get; set; }
        public DbSet<vw_optimal_setting_fleet> vw_optimal_setting_fleet { get; set; }
        public DbSet<tbl_r_history_setting_fleet> tbl_r_history_setting_fleet { get; set; }
        public DbSet<tbl_t_setting_operator> tbl_t_setting_operator { get; set; }
        public DbSet<vw_setting_operator> vw_setting_operator { get; set; }
        public DbSet<vw_unit_breakdown> vw_unit_breakdown { get; set; }
        public DbSet<vw_pdty_unit> vw_pdty_unit { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
                optionsBuilder.UseSqlServer(new LibBaseUrl().getDB_OSFConnectionString());
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
        }
    }
}