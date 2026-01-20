using QLHocTapSinhVien.Models;
using QLHocTapSinhVien.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLHocTapSinhVien.Servies
{
    public class ClassServies
    {
        private ConnectDatabase dbConnection = new ConnectDatabase();
        #region Quỳnh
        public DataTable GetHocKy(string maGV)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = dbConnection.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("sp_GV_GetHocKy", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@MaGV", maGV));
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt;
        }

        public DataTable GetMonHoc(string maGV, string hocKy)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = dbConnection.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("sp_GV_GetMonHoc", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@MaGV", maGV));
                    cmd.Parameters.Add(new SqlParameter("@HocKy", hocKy));
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt;
        }

        public DataTable GetLopHocPhan(string maGV, string hocKy, string maMonHoc)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = dbConnection.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("sp_GV_GetLopHocPhan", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@MaGV", maGV));
                    cmd.Parameters.Add(new SqlParameter("@HocKy", hocKy));
                    cmd.Parameters.Add(new SqlParameter("@MaMonHoc", maMonHoc));
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt;
        }
        public DataTable GetMonHocDaDay(string maGV, string hocKy)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = dbConnection.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("sp_GV_GetMonHocDaDay", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@MaGV", maGV));
                    cmd.Parameters.Add(new SqlParameter("@HocKy", hocKy));
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt;
        }
        public DataTable GetLopHocPhanByHocKy(string maGV, string hocKy)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = dbConnection.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("sp_GV_GetLopHocPhanByHocKy", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@MaGV", maGV));
                    cmd.Parameters.Add(new SqlParameter("@HocKy", hocKy));
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt;
        }
        #endregion
        #region Nghĩa
        public DataTable GetAllLop()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = dbConnection.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("sp_AD_GetAllLop", conn))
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
        #region Hảo
        public List<ClassModel> GetAll()
        {
            List<ClassModel> list = new List<ClassModel>();
            using (SqlConnection conn = dbConnection.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("sp_GetAllLopHocPhan", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new ClassModel
                    {
                        MaLopHP = reader["malophp"].ToString(),
                        MaMon = reader["mamon"].ToString(),
                        MaGV = reader["magv"].ToString(),
                        SoTinChi = Convert.ToInt32(reader["sotinchi"]),
                        HocKy_NienHoc = reader["hocky_nienhoc"].ToString(),
                        TenMon = reader["tenmon"].ToString(),
                        Hotengv = reader["hotengv"].ToString()
                    });
                }
            }
            return list;
        }

        public bool Insert(ClassModel lop)
        {
            using (SqlConnection conn = dbConnection.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("sp_InsertLopHocPhan", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@MaLopHP", lop.MaLopHP);
                cmd.Parameters.AddWithValue("@MaMon", lop.MaMon);
                cmd.Parameters.AddWithValue("@MaGV", lop.MaGV);
                cmd.Parameters.AddWithValue("@SoTinChi", lop.SoTinChi);
                cmd.Parameters.AddWithValue("@HocKy_NienHoc", lop.HocKy_NienHoc);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Update(ClassModel lop)
        {
            using (SqlConnection conn = dbConnection.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("sp_UpdateLopHocPhan", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@MaLopHP", lop.MaLopHP);
                cmd.Parameters.AddWithValue("@MaMon", lop.MaMon);
                cmd.Parameters.AddWithValue("@MaGV", lop.MaGV);
                cmd.Parameters.AddWithValue("@SoTinChi", lop.SoTinChi);
                cmd.Parameters.AddWithValue("@HocKy_NienHoc", lop.HocKy_NienHoc);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(string maLopHP)
        {
            using (SqlConnection conn = dbConnection.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("sp_DeleteLopHocPhan", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaLopHP", maLopHP);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public List<ClassModel> Search(string keyword)
        {
            List<ClassModel> list = new List<ClassModel>();
            using (SqlConnection conn = dbConnection.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("sp_SearchLopHocPhan", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Keyword", keyword);

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new ClassModel
                    {
                        MaLopHP = reader["malophp"].ToString(),
                        MaMon = reader["mamon"].ToString(),
                        MaGV = reader["magv"].ToString(),
                        SoTinChi = Convert.ToInt32(reader["sotinchi"]),
                        HocKy_NienHoc = reader["hocky_nienhoc"].ToString(),
                        TenMon = reader["tenmon"].ToString(),
                        Hotengv = reader["hotengv"].ToString()
                    });
                }
            }
            return list;
        }
        #endregion
    }
}
