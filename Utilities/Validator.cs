using Guna.UI2.WinForms;
using QLHocTapSinhVien.Servies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLHocTapSinhVien.Utilities
{
    internal class Validator
    {
        #region ===== MonHoc =====

        internal static bool ValidateMonHoc(string maMon, string tenMon, string soTinChi, string soTietLT, string soTietTH, string maBoMon)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(maMon))
                {
                    MessageBox.Show("❌ Mã môn không được để trống!");
                    return false;
                }

                if (string.IsNullOrWhiteSpace(tenMon))
                {
                    MessageBox.Show("❌ Tên môn không được để trống!");
                    return false;
                }

                if (string.IsNullOrWhiteSpace(soTinChi))
                {
                    MessageBox.Show("❌ Số tín chỉ không được để trống!");
                    return false;
                }
                if (!int.TryParse(soTinChi, out int soTin) || soTin <= 0)
                {
                    MessageBox.Show("❌ Số tín chỉ phải là số nguyên dương!");
                    return false;
                }

                if (string.IsNullOrWhiteSpace(soTietLT))
                {
                    MessageBox.Show("❌ Số tiết lý thuyết không được để trống!");
                    return false;
                }
                if (!int.TryParse(soTietLT, out int lt) || lt < 0)
                {
                    MessageBox.Show("❌ Số tiết lý thuyết không hợp lệ!");
                    return false;
                }

                if (string.IsNullOrWhiteSpace(soTietTH))
                {
                    MessageBox.Show("❌ Số tiết thực hành không được để trống!");
                    return false;
                }
                if (!int.TryParse(soTietTH, out int th) || th < 0)
                {
                    MessageBox.Show("❌ Số tiết thực hành không hợp lệ!");
                    return false;
                }

                if (string.IsNullOrWhiteSpace(maBoMon))
                {
                    MessageBox.Show("❌ Mã bộ môn không được để trống!");
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Lỗi ValidateMonHoc: " + ex.Message);
                return false;
            }
        }

        internal static bool IsDuplicateMonHoc(string maMon, SubjectService dal)
        {
            try
            {
                foreach (var mh in dal.GetAll())
                {
                    if (mh.MaMon.Trim().Equals(maMon.Trim(), StringComparison.OrdinalIgnoreCase))
                        return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Lỗi kiểm tra trùng mã môn: " + ex.Message);
                return true;
            }
        }

        internal static bool CheckMonHocExists(string maMon, SubjectService dal)
        {
            try
            {
                foreach (var mh in dal.GetAll())
                {
                    if (mh.MaMon.Trim().Equals(maMon.Trim(), StringComparison.OrdinalIgnoreCase))
                        return true;
                }

                MessageBox.Show("❌ Mã môn không tồn tại!");
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Lỗi kiểm tra môn học tồn tại: " + ex.Message);
                return false;
            }
        }

        #endregion
        #region ===== LopHocPhan =====

        internal static bool ValidateLopHocPhan(string maLop, string maMon, string maGV,
            string soTinChi, string hocKy)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(maLop))
                {
                    MessageBox.Show("❌ Mã lớp học phần không được để trống!");
                    return false;
                }

                if (string.IsNullOrWhiteSpace(maMon))
                {
                    MessageBox.Show("❌ Mã môn không được để trống!");
                    return false;
                }

                if (string.IsNullOrWhiteSpace(maGV))
                {
                    MessageBox.Show("❌ Mã giảng viên không được để trống!");
                    return false;
                }

                if (!int.TryParse(soTinChi, out int soTin) || soTin <= 0)
                {
                    MessageBox.Show("❌ Số tín chỉ phải là số nguyên dương!");
                    return false;
                }

                if (string.IsNullOrWhiteSpace(hocKy))
                {
                    MessageBox.Show("❌ Học kỳ/Năm học không được để trống!");
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Lỗi ValidateLopHocPhan: " + ex.Message);
                return false;
            }
        }

        internal static bool IsDuplicateLopHocPhan(string maLop, ClassServies dal)
        {
            try
            {
                foreach (var lhp in dal.GetAll())
                {
                    if (lhp.MaLopHP.Trim().Equals(maLop.Trim(), StringComparison.OrdinalIgnoreCase))
                        return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Lỗi kiểm tra trùng mã lớp học phần: " + ex.Message);
                return true;
            }
        }

        internal static bool CheckLopHocPhanExists(string maLop, ClassServies dal)
        {
            try
            {
                foreach (var lhp in dal.GetAll())
                {
                    if (lhp.MaLopHP.Trim().Equals(maLop.Trim(), StringComparison.OrdinalIgnoreCase))
                        return true;
                }

                MessageBox.Show("❌ Mã lớp học phần không tồn tại!");
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Lỗi kiểm tra lớp học phần tồn tại: " + ex.Message);
                return false;
            }
        }
        #endregion
        #region Việt Anh
        public static bool IsNotEmpty(Guna2TextBox txt, ErrorProvider err, string message)
        {
            if (string.IsNullOrWhiteSpace(txt.Text))
            {
                err.SetError(txt, message); 
                return false;
            }
            err.SetError(txt, null);
            return true;
        }
        public static bool HasSelection(ComboBox cbo, ErrorProvider err, string message)
        {
            if (cbo.SelectedIndex == -1)
            {
                err.SetError(cbo, message);
                return false;
            }
            err.SetError(cbo, null);
            return true;
        }

        public static bool IsEmail(Guna2TextBox txt, ErrorProvider err, string message)
        {
            string pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            if (string.IsNullOrWhiteSpace(txt.Text) || !Regex.IsMatch(txt.Text, pattern))
            {
                err.SetError(txt, message);
                return false;
            }
            err.SetError(txt, null);
            return true;
        }
        public static bool IsDateInPastOrToday(DateTimePicker dtp, ErrorProvider err, string message)
        {
            if (dtp.Value.Date > DateTime.Now.Date)
            {
                err.SetError(dtp, message);
                return false;
            }
            err.SetError(dtp, null);
            return true;
        }
        public static bool IsPhoneNumber(Guna2TextBox txt, ErrorProvider err, string message)
        {
            string pattern = @"^0[0-9]{9}$";
            if (string.IsNullOrWhiteSpace(txt.Text) || !Regex.IsMatch(txt.Text, pattern))
            {
                err.SetError(txt, message);
                return false;
            }
            err.SetError(txt, null);
            return true;
        }
        #endregion
    }
}
