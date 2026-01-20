using QLHocTapSinhVien.Models;
using QLHocTapSinhVien.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLHocTapSinhVien.Servies
{
    public class AdminService
    {
        private ConnectDatabase dbConnection = new ConnectDatabase();
        #region Nghĩa
        public DashboardStatsModel GetDashboardStats()
        {
            DashboardStatsModel stats = null;
            using (SqlConnection conn = dbConnection.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("sp_AD_GetDashboardStats", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            stats = new DashboardStatsModel
                            {
                                TotalStudents = (int)reader["TotalStudents"],
                                TotalTeachers = (int)reader["TotalTeachers"],
                                TotalCourseSections = (int)reader["TotalCourseSections"],
                                CurrentSemester = reader["CurrentSemester"].ToString()
                            };
                        }
                    }
                }
            }
            return stats ?? new DashboardStatsModel(); 
        }
        public DataTable GetAcademicWarnings()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = dbConnection.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("sp_AD_GetAcademicWarnings", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt;
        }
        #endregion
    }
}
