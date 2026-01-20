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
    public class TeacherService
    {
        private ConnectDatabase dbConnection = new ConnectDatabase();
        #region Quỳnh
        public TeacherModel GetGiangVienInfo(string maGV)
        {
            TeacherModel gv = null;
            using (SqlConnection conn = dbConnection.GetConnection())
            {
                conn.Open();
                string query = "sp_GetGiangVienInfo";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@MaGV", maGV));

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            gv = new TeacherModel
                            {
                                MaGV = reader["magv"].ToString(),
                                HoTen = reader["hotengv"].ToString(),
                                NgaySinh = Convert.ToDateTime(reader["ngaysinh"]),
                                GioiTinh = reader["gioitinh"].ToString(),
                                Email = reader["email"].ToString(),
                                SoDienThoai = reader["sdt"].ToString(), 
                                AnhDaiDien = reader["anhdaidien"].ToString(), 
                                TenBoMon = reader["tenbomon"].ToString()
                            };
                        }
                    }
                }
            }
            return gv;
        }

        public DataTable GetThongKeXepLoai(string maGV)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = dbConnection.GetConnection())
            {
                conn.Open();
                string query = "sp_GetThongKeXepLoai";
                using (SqlCommand cmd = new SqlCommand(query, conn))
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
        public DataTable GetAllBoMon()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = dbConnection.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("sp_GetAllBoMon", conn))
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
        public TeacherModel GetGiangVienDetails(string maGV)
        {
            TeacherModel gv = null;
            using (SqlConnection conn = dbConnection.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("sp_GetGiangVienDetails", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@MaGV", maGV));

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            gv = new TeacherModel
                            {
                                MaGV = reader["magv"].ToString(),
                                HoTen = reader["hotengv"].ToString(),
                                GioiTinh = reader["gioitinh"].ToString(),
                                NgaySinh = Convert.ToDateTime(reader["ngaysinh"]),
                                Email = reader["email"].ToString(),
                                SoDienThoai = reader["sdt"].ToString(),
                                AnhDaiDien = reader["anhdaidien"].ToString(),
                                MaBoMon = reader["mabomon"].ToString()
                            };
                        }
                    }
                }
            }
            return gv;
        }
        public void UpdateGiangVien(TeacherModel gv)
        {
            using (SqlConnection conn = dbConnection.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("sp_UpdateGiangVien", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@MaGV", gv.MaGV));
                    cmd.Parameters.Add(new SqlParameter("@HoTen", gv.HoTen));
                    cmd.Parameters.Add(new SqlParameter("@GioiTinh", gv.GioiTinh));
                    cmd.Parameters.Add(new SqlParameter("@NgaySinh", gv.NgaySinh));
                    cmd.Parameters.Add(new SqlParameter("@Email", gv.Email));
                    cmd.Parameters.Add(new SqlParameter("@SoDienThoai", gv.SoDienThoai));
                    cmd.Parameters.Add(new SqlParameter("@AnhDaiDien", gv.AnhDaiDien));
                    cmd.Parameters.Add(new SqlParameter("@MaBoMon", gv.MaBoMon));

                    cmd.ExecuteNonQuery();
                }
            }
        }
        #endregion
        #region Nghĩa
        public TeacherModel ADGetGiangVienDetails(string maGV)
        {
            TeacherModel gv = null;
            using (SqlConnection conn = dbConnection.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("sp_AD_GetGiangVienDetails", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@MaGV", maGV));

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            gv = new TeacherModel
                            {
                                MaGV = reader["magv"].ToString(),
                                HoTen = reader["hotengv"].ToString(),
                                GioiTinh = reader["gioitinh"].ToString(),
                                NgaySinh = Convert.ToDateTime(reader["ngaysinh"]),
                                Email = reader["email"].ToString(),
                                SoDienThoai = reader["sdt"].ToString(),
                                MaBoMon = reader["mabomon"].ToString()
                            };
                        }
                    }
                }
            }
            return gv;
        }
        public void InsertTeacher(TeacherModel gv)
        {
            using (SqlConnection conn = dbConnection.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("sp_AD_InsertTeacher", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@HoTen", gv.HoTen));
                    cmd.Parameters.Add(new SqlParameter("@GioiTinh", gv.GioiTinh));
                    cmd.Parameters.Add(new SqlParameter("@NgaySinh", gv.NgaySinh));
                    cmd.Parameters.Add(new SqlParameter("@Email", gv.Email));
                    cmd.Parameters.Add(new SqlParameter("@SoDienThoai", gv.SoDienThoai));
                    cmd.Parameters.Add(new SqlParameter("@MaBoMon", gv.MaBoMon));
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public void ADUpdateGiangVien(TeacherModel gv)
        {
            using (SqlConnection conn = dbConnection.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("sp_AD_UpdateGiangVien", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@HoTen", gv.HoTen));
                    cmd.Parameters.Add(new SqlParameter("@GioiTinh", gv.GioiTinh));
                    cmd.Parameters.Add(new SqlParameter("@NgaySinh", gv.NgaySinh));
                    cmd.Parameters.Add(new SqlParameter("@Email", gv.Email));
                    cmd.Parameters.Add(new SqlParameter("@SoDienThoai", gv.SoDienThoai));
                    cmd.Parameters.Add(new SqlParameter("@MaBoMon", gv.MaBoMon));
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public DataTable GetAllTeachers()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = dbConnection.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("sp_AD_GetAllTeachers", conn))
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
        public void DeleteTeacher(string maGV)
        {
            using (SqlConnection conn = dbConnection.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("sp_AD_DeleteTeacher", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@MaGV", maGV));
                    cmd.ExecuteNonQuery();
                }
            }
        }
        #endregion
    }
}
