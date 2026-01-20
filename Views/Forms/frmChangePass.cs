using QLHocTapSinhVien.Servies;
using QLHocTapSinhVien.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLHocTapSinhVien.Views.Forms
{
    public partial class frmChangePass : Form
    {
        private UserService userService = new UserService();
        private string _userid;
        public frmChangePass(string userid)
        {
            InitializeComponent();
            _userid = userid;
        }

        private void picExitDoimatkhau_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLuuThayDoi_Click(object sender, EventArgs e)
        {
            string matKhauCu = txtboxMatkhaucu.Text;
            string matKhauMoi = txtboxMatkhaumoi.Text;
            string xacNhanMatKhau = txtboxXacnhanMKmoi.Text;

            if (string.IsNullOrWhiteSpace(matKhauCu) ||
                string.IsNullOrWhiteSpace(matKhauMoi) ||
                string.IsNullOrWhiteSpace(xacNhanMatKhau))
            {
                HienThiThongBao("Lỗi", "Vui lòng nhập đầy đủ thông tin.", Guna.UI2.WinForms.MessageDialogIcon.Warning);
                return;
            }

            if (matKhauMoi != xacNhanMatKhau)
            {
                HienThiThongBao("Lỗi", "Mật khẩu mới và xác nhận mật khẩu không khớp.", Guna.UI2.WinForms.MessageDialogIcon.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(_userid))
            {
                HienThiThongBao("Lỗi", "Không xác định được người dùng. Vui lòng đăng nhập lại.", Guna.UI2.WinForms.MessageDialogIcon.Error);
                return;
            }

            string hashedMatKhauCu = HashPass.HashPassword(matKhauCu);
            string hashedMatKhauMoi = HashPass.HashPassword(matKhauMoi);

            try
            {
                int resultCode = userService.ChangePassword(_userid, hashedMatKhauCu, hashedMatKhauMoi);

                switch (resultCode)
                {
                    case 1: // Thành công
                        HienThiThongBao("Thành công", "Đổi mật khẩu thành công!", Guna.UI2.WinForms.MessageDialogIcon.Information);
                        txtboxMatkhaucu.Clear();
                        txtboxMatkhaumoi.Clear();
                        txtboxXacnhanMKmoi.Clear();
                        break;
                    case 0: // Sai mật khẩu cũ
                        HienThiThongBao("Lỗi", "Mật khẩu cũ không chính xác.", Guna.UI2.WinForms.MessageDialogIcon.Error);
                        break;
                    case -1: // User không tồn tại
                        HienThiThongBao("Lỗi", "Không tìm thấy thông tin người dùng.", Guna.UI2.WinForms.MessageDialogIcon.Error);
                        break;
                    default:
                        HienThiThongBao("Lỗi", "Đã xảy ra lỗi không xác định khi đổi mật khẩu.", Guna.UI2.WinForms.MessageDialogIcon.Error);
                        break;
                }
            }
            catch (Exception ex)
            {
                HienThiThongBao("Lỗi CSDL", "Đã xảy ra lỗi: " + ex.Message, Guna.UI2.WinForms.MessageDialogIcon.Error);
            }
        }
        private void HienThiThongBao(string title, string text, Guna.UI2.WinForms.MessageDialogIcon icon)
        {
            Guna.UI2.WinForms.Guna2MessageDialog msgDialog = new Guna.UI2.WinForms.Guna2MessageDialog();
            msgDialog.Caption = title;
            msgDialog.Text = text;
            msgDialog.Icon = icon;
            msgDialog.Style = Guna.UI2.WinForms.MessageDialogStyle.Default;
            msgDialog.Buttons = Guna.UI2.WinForms.MessageDialogButtons.OK;
            msgDialog.Show();
        }
    }
}
