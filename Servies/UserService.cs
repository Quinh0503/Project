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
    public class UserService
    {
        private ConnectDatabase db = new ConnectDatabase();
        #region Việt Anh 
        public List<string> ValidateUser(string username, string hashedPassword)
        {
            try
            {
                using (var conn = db.GetConnection()) 
                {
                    conn.Open();
                    string procedureName = "sp_ValidateUser";

                    using (SqlCommand cmd = new SqlCommand(procedureName, conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Username", username);
                        cmd.Parameters.AddWithValue("@HashedPassword", hashedPassword);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string userId = reader["userid"].ToString();
                                string role = reader["role"].ToString();
                                string trangthai = reader["trangthai"].ToString();

                                List<string> userResult = new List<string>();
                                userResult.Add(userId);
                                userResult.Add(role);
                                userResult.Add(trangthai);

                                return userResult;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi khi xác thực người dùng: " + ex.Message);
                throw new Exception("Lỗi khi xác thực người dùng: " + ex.Message);
            }
            return null; 
        }

        public bool CheckEmailExists(string email)
        {
            try
            {
                using (var conn = db.GetConnection())
                {
                    conn.Open();
                    string procedureName = "sp_CheckEmailExists";

                    using (SqlCommand cmd = new SqlCommand(procedureName, conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Email", email);

                        int result = (int)cmd.ExecuteScalar();
                        return result == 1;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi khi kiểm tra email: " + ex.Message);
                throw new Exception("Lỗi khi kiểm tra email: " + ex.Message);
            }
        }
        public int UpdatePasswordByEmail(string email, string hashedPassword)
        {
            try
            {
                using (var conn = db.GetConnection())
                {
                    conn.Open();
                    string procedureName = "sp_UpdatePasswordByEmail";

                    using (SqlCommand cmd = new SqlCommand(procedureName, conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Email", email);
                        cmd.Parameters.AddWithValue("@HashedPassword", hashedPassword);

                        return (int)cmd.ExecuteScalar();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi khi cập nhật mật khẩu: " + ex.Message);
                throw new Exception("Lỗi khi cập nhật mật khẩu: " + ex.Message);
            }
        }
        public int ChangePassword(string userId, string oldHashedPassword, string newHashedPassword)
        {
            try
            {
                using (var conn = db.GetConnection())
                {
                    conn.Open();
                    string procedureName = "sp_ChangePassword";

                    using (SqlCommand cmd = new SqlCommand(procedureName, conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@UserID", userId);
                        cmd.Parameters.AddWithValue("@OldHashedPassword", oldHashedPassword);
                        cmd.Parameters.AddWithValue("@NewHashedPassword", newHashedPassword);

                        int resultCode = (int)cmd.ExecuteScalar();
                        return resultCode;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi khi đổi mật khẩu: " + ex.Message);
                throw new Exception("Lỗi CSDL khi đổi mật khẩu: " + ex.Message);
            }
        }
        #endregion
        #region Nghĩa

        public DataTable GetAllUsers()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("sp_AD_GetAllUsers", conn))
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

        public void ResetPassword(string userId, string plainPassword)
        {
            string hashedPassword = HashPass.HashPassword(plainPassword);

            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("sp_AD_ResetPassword", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@UserID", userId));
                    cmd.Parameters.Add(new SqlParameter("@HashedPassword", hashedPassword));
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public void ToggleLockUser(string userId)
        {
            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("sp_AD_ToggleLockUser", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@UserID", userId));
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public void DeleteUserAndProfile(string userId)
        {
            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("sp_AD_DeleteUserAndProfile", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@UserID", userId));
                    cmd.ExecuteNonQuery();
                }
            }
        }
        #endregion
    }
}

