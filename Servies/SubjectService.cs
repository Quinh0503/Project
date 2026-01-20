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
    public class SubjectService
    {
        private ConnectDatabase db = new ConnectDatabase();
        #region Việt Anh
        public DataTable GetMonHocByMaSVAndHocKy(string maSV, string hocKy)
        {
            DataTable dt = new DataTable();
            try
            {
                using (var conn = db.GetConnection())
                {
                    conn.Open();
                    string procedureName = "sp_GetMonHocByMaSVAndHocKy";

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
                Console.WriteLine("Lỗi khi lấy môn học: " + ex.Message);
                throw;
            }
            return dt;
        }
        public List<SubjectModel> GetChuongTrinhKhungBySV(string maSV)
        {
            List<SubjectModel> monHocList = new List<SubjectModel>();
            try
            {
                using (var conn = db.GetConnection())
                {
                    conn.Open();
                    string procedureName = "sp_GetChuongTrinhKhungBySV"; 

                    using (SqlCommand cmd = new SqlCommand(procedureName, conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@MaSV", maSV); 

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                SubjectModel monHoc = new SubjectModel
                                {
                                    MaMon = reader["mamon"].ToString(),
                                    TenMon = reader["tenmon"].ToString(),
                                    SoTinChi = Convert.ToInt32(reader["sotinchi"]),
                                    SoTietLT = Convert.ToInt32(reader["sotiet_lt"]),
                                    SoTietTH = Convert.ToInt32(reader["sotiet_th"])
                                };
                                monHocList.Add(monHoc);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi khi lấy chương trình khung: " + ex.Message);
                throw;
            }
            return monHocList;
        }
        public int GetTongTinChiChuongTrinhKhungBySV(string maSV)
        {
            try
            {
                using (var conn = db.GetConnection())
                {
                    conn.Open();
                    string procedureName = "sp_GetTongTinChiChuongTrinhKhungBySV";
                    using (SqlCommand cmd = new SqlCommand(procedureName, conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@MaSV", maSV);

                        return (int)cmd.ExecuteScalar();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi khi lấy tổng tín chỉ: " + ex.Message);
                throw;
            }
        }
        public int GetSoTinChiDaDat(string maSV)
        {
            try
            {
                using (var conn = db.GetConnection())
                {
                    conn.Open();
                    string procedureName = "sp_GetSoTinChiDaDat";
                    using (SqlCommand cmd = new SqlCommand(procedureName, conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@MaSV", maSV);

                        return (int)cmd.ExecuteScalar();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi khi lấy tín chỉ đã đạt: " + ex.Message);
                throw;
            }
        }
        #endregion
        #region Hảo
        public List<MonHocModel> GetAll()
        {
            List<MonHocModel> list = new List<MonHocModel>();
            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("sp_GetAllMonHoc", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new MonHocModel
                    {
                        MaMon = reader["mamon"].ToString(),
                        TenMon = reader["tenmon"].ToString(),
                        SoTinChi = Convert.ToInt32(reader["sotinchi"]),
                        SoTiet_LT = Convert.ToInt32(reader["sotiet_lt"]),
                        SoTiet_TH = Convert.ToInt32(reader["sotiet_th"]),
                        Mabomon = reader["mabomon"].ToString(),
                        TenBoMon = reader["tenbomon"] != DBNull.Value ? reader["tenbomon"].ToString() : "",
                        TenKhoa = reader["tenkhoa"] != DBNull.Value ? reader["tenkhoa"].ToString() : ""
                    });
                }
            }
            return list;
        }

        public bool Insert(MonHocModel mh)
        {
            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("sp_InsertMonHoc", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaMon", mh.MaMon);
                cmd.Parameters.AddWithValue("@TenMon", mh.TenMon);
                cmd.Parameters.AddWithValue("@SoTinChi", mh.SoTinChi);
                cmd.Parameters.AddWithValue("@SoTiet_LT", mh.SoTiet_LT);
                cmd.Parameters.AddWithValue("@SoTiet_TH", mh.SoTiet_TH);
                cmd.Parameters.AddWithValue("@Mabomon", mh.Mabomon);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Update(MonHocModel mh)
        {
            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("sp_UpdateMonHoc", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaMon", mh.MaMon);
                cmd.Parameters.AddWithValue("@TenMon", mh.TenMon);
                cmd.Parameters.AddWithValue("@SoTinChi", mh.SoTinChi);
                cmd.Parameters.AddWithValue("@SoTiet_LT", mh.SoTiet_LT);
                cmd.Parameters.AddWithValue("@SoTiet_TH", mh.SoTiet_TH);
                cmd.Parameters.AddWithValue("@Mabomon", mh.Mabomon);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(string maMon)
        {
            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("sp_DeleteMonHoc", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaMon", maMon);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public List<MonHocModel> Search(string keyword)
        {
            List<MonHocModel> list = new List<MonHocModel>();
            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("sp_SearchMonHoc", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Keyword", keyword);

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new MonHocModel
                    {
                        MaMon = reader["mamon"].ToString(),
                        TenMon = reader["tenmon"].ToString(),
                        SoTinChi = Convert.ToInt32(reader["sotinchi"]),
                        SoTiet_LT = Convert.ToInt32(reader["sotiet_lt"]),
                        SoTiet_TH = Convert.ToInt32(reader["sotiet_th"]),
                        Mabomon = reader["mabomon"].ToString(),
                        TenBoMon = reader["tenbomon"] != DBNull.Value ? reader["tenbomon"].ToString() : "",
                        TenKhoa = reader["tenkhoa"] != DBNull.Value ? reader["tenkhoa"].ToString() : ""
                    });
                }
            }
            return list;
        }
        #endregion
    }
}
