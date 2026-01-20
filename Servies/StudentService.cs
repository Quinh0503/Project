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

namespace QLHocTapSinhVien.Servies
{
    public class StudentService
    {
        private ConnectDatabase db = new ConnectDatabase();
        #region Việt Anh
        public StudentModel GetSinhVienByMaSV(string maSV)
        {
            StudentModel sv = null;
            try
            {
                using (var conn = db.GetConnection())
                {
                    conn.Open();
                    string procedureName = "sp_GetSinhVienByMaSV";
                    using (SqlCommand cmd = new SqlCommand(procedureName, conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@MaSV", maSV);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                sv = new StudentModel
                                {
                                    MaSV = reader["masv"].ToString(),
                                    HoTen = reader["hoten"].ToString(),
                                    NgaySinh = Convert.ToDateTime(reader["ngaysinh"]),
                                    GioiTinh = reader["gioitinh"].ToString(),
                                    Khoa = reader["tenkhoa"].ToString(),
                                    LopHoc = reader["tenlop"].ToString(),
                                    MaLop = reader["malop"].ToString(),
                                    ChuyenNganh = reader["tenchuyennganh"].ToString(),
                                    BacDaoTao = reader["bacdaotao"].ToString(),
                                    Email = reader["email"].ToString(),
                                    DienThoai = reader["dienthoai"].ToString(),
                                    DiemTB = Convert.ToDouble(reader["DiemTB"]),
                                    AnhDaiDien = reader["anhdaidien"].ToString()
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi khi lấy thông tin sinh viên: " + ex.Message);
                throw new Exception("Lỗi CSDL: " + ex.Message);
            }
            return sv;
        }
        public bool UpdateStudent(StudentModel sv)
        {
            try
            {
                using (var conn = db.GetConnection())
                {
                    conn.Open();
                    string procedureName = "sp_UpdateSinhVien";
                    using (SqlCommand cmd = new SqlCommand(procedureName, conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@MaSV", sv.MaSV);
                        cmd.Parameters.AddWithValue("@HoTen", sv.HoTen);
                        cmd.Parameters.AddWithValue("@NgaySinh", sv.NgaySinh);
                        cmd.Parameters.AddWithValue("@GioiTinh", sv.GioiTinh);
                        cmd.Parameters.AddWithValue("@DienThoai", sv.DienThoai);
                        cmd.Parameters.AddWithValue("@Email", sv.Email);
                        cmd.Parameters.AddWithValue("@BacDaoTao", sv.BacDaoTao);
                        cmd.Parameters.AddWithValue("@MaLop", sv.MaLop);

                        if (string.IsNullOrEmpty(sv.AnhDaiDien))
                        {
                            cmd.Parameters.AddWithValue("@AnhDaiDien", DBNull.Value);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@AnhDaiDien", sv.AnhDaiDien);
                        }

                        int rowsAffected = cmd.ExecuteNonQuery();

                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi khi cập nhật sinh viên: " + ex.Message);
                throw new Exception("Lỗi CSDL khi cập nhật: " + ex.Message);
            }
        }
        #endregion
        #region Nghĩa
        public StudentModel GetStudentDetails(string maSV)
        {
            StudentModel sv = null;
            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("sp_AD_GetStudentDetails", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@MaSV", maSV));

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            sv = new StudentModel
                            {
                                MaSV = reader["masv"].ToString(),
                                HoTen = reader["hoten"].ToString(),
                                NgaySinh = Convert.ToDateTime(reader["ngaysinh"]),
                                GioiTinh = reader["gioitinh"].ToString(),
                                DienThoai = reader["dienthoai"].ToString(),
                                Email = reader["email"].ToString(),
                                MaLop = reader["malop"].ToString()
                            };
                        }
                    }
                }
            }
            return sv; 
        }

        public DataTable GetAllStudents()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("sp_AD_GetAllStudents", conn))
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

        public void InsertStudent(StudentModel sv)
        {
            string defaultPassword = "123456";
            string hashedPassword = HashPass.HashPassword(defaultPassword);

            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("sp_AD_InsertStudent", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@HoTen", sv.HoTen));
                    cmd.Parameters.Add(new SqlParameter("@NgaySinh", sv.NgaySinh));
                    cmd.Parameters.Add(new SqlParameter("@GioiTinh", sv.GioiTinh));
                    cmd.Parameters.Add(new SqlParameter("@DienThoai", sv.DienThoai));
                    cmd.Parameters.Add(new SqlParameter("@Email", sv.Email));
                    cmd.Parameters.Add(new SqlParameter("@MaLop", sv.MaLop));

                    cmd.Parameters.Add(new SqlParameter("@HashedPassword", hashedPassword));
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void ADUpdateStudent(StudentModel sv)
        {
            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("sp_AD_UpdateStudent", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@HoTen", sv.HoTen));
                    cmd.Parameters.Add(new SqlParameter("@NgaySinh", sv.NgaySinh));
                    cmd.Parameters.Add(new SqlParameter("@GioiTinh", sv.GioiTinh));
                    cmd.Parameters.Add(new SqlParameter("@DienThoai", sv.DienThoai));
                    cmd.Parameters.Add(new SqlParameter("@Email", sv.Email));
                    cmd.Parameters.Add(new SqlParameter("@MaLop", sv.MaLop));
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteStudent(string maSV)
        {
            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("sp_AD_DeleteStudent", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@MaSV", maSV));
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public DataTable SearchStudent(string keyword)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("sp_AD_SearchStudent", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@Keyword", keyword));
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
