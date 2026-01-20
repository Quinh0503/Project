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
    public class StatisticsServies
    {
        private ConnectDatabase db = new ConnectDatabase();
        #region Hảo
        public int TongSoSinhVien()
        {
            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("sp_TongSoSinhVien", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public int TongSoGiangVien()
        {
            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("sp_TongSoGiangVien", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public int TongSoMonHoc()
        {
            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("sp_TongSoMonHoc", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public int TongSoLopHoc()
        {
            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("sp_TongSoLopHoc", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public DataTable ThongKeTheoMonHoc()
        {
            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("sp_ThongKeTheoMonHoc", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        public DataTable ThongKeTheoLopHoc()
        {
            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("sp_ThongKeTheoLopHoc", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }
        #endregion
    }
}
