using QLHocTapSinhVien.Models;
using QLHocTapSinhVien.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.Odbc;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLHocTapSinhVien.Servies
{
    public class ScoreService
    {
        private ConnectDatabase db = new ConnectDatabase();
        #region Việt Anh
        public DataTable GetHocKyDaHoc(string maSV)
        {
            DataTable dt = new DataTable();
            try
            {
                using (var conn = db.GetConnection())
                {
                    conn.Open();
                    string procedureName = "sp_GetHocKyDaHoc";

                    using (SqlCommand cmd = new SqlCommand(procedureName, conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@MaSV", maSV);

                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi khi lấy học kỳ: " + ex.Message);
                throw;
            }
            return dt;
        }
        public DataTable GetBangDiemByHocKy(string maSV, string hocKy)
        {
            DataTable dt = new DataTable();
            try
            {
                using (var conn = db.GetConnection())
                {
                    conn.Open();
                    string procedureName = "sp_GetBangDiemByHocKy";

                    using (SqlCommand cmd = new SqlCommand(procedureName, conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@MaSV", maSV);
                        cmd.Parameters.AddWithValue("@HocKy", hocKy);

                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi khi lấy bảng điểm: " + ex.Message);
                throw;
            }
            return dt;
        }
        #endregion
        #region Quỳnh
        public DataTable GetKetQua(string maLopHP)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("sp_GV_GetKetQua", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@MaLopHP", maLopHP));
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt;
        }
        public DataTable GetBangDiem_Editable(string maLopHP)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("sp_GV_GetBangDiem_Editable", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@MaLopHP", maLopHP));
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt;
        }

        public void UpdateDiem(string maLopHP, string maSV, float diemTX, float diemCK)
        {
            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("sp_GV_UpdateDiem", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@MaLopHP", maLopHP));
                    cmd.Parameters.Add(new SqlParameter("@MaSV", maSV));
                    cmd.Parameters.Add(new SqlParameter("@DiemTX", diemTX));
                    cmd.Parameters.Add(new SqlParameter("@DiemCK", diemCK));

                    cmd.ExecuteNonQuery();
                }
            }
        }
        #endregion
    }
}
