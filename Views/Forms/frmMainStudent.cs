using QLHocTapSinhVien.Views.UserControls;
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
    public partial class frmMainStudent : Form
    {
        string _masv;
        private SVHomeStudent ucTrangChu;
        private SVScore ucKetQuaHocTap;
        private SVClass ucLopHocPhan;
        private SVFrameworkProgram ucChuongTrinhKhung;
        public frmMainStudent(string masv)
        {
            InitializeComponent();
            _masv = masv;
            ucTrangChu = new SVHomeStudent(_masv);
            ucKetQuaHocTap = new SVScore(_masv);
            ucLopHocPhan = new SVClass(_masv);
            ucChuongTrinhKhung = new SVFrameworkProgram(_masv);
        }
        private void ChangePanel(UserControl uc)
        {
            panelControl.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            panelControl.Controls.Add(uc);
        }

        private void frmMainStudent_Load(object sender, EventArgs e)
        {
            ChangePanel(ucTrangChu);
        }

        private void btnTrangchu_Click(object sender, EventArgs e)
        {
            ChangePanel(ucTrangChu);
        }

        private void btnKetquahoctap_Click(object sender, EventArgs e)
        {
            ChangePanel(ucKetQuaHocTap);
        }

        private void btnLopHocPhan_Click(object sender, EventArgs e)
        {
            ChangePanel(ucLopHocPhan);
        }

        private void btnChuongtrinhkhung_Click(object sender, EventArgs e)
        {
            ChangePanel(ucChuongTrinhKhung);
        }

        private void btnDoimatKhau_Click(object sender, EventArgs e)
        {
            frmChangePass popupDoiMatKhau = new frmChangePass(_masv);

            popupDoiMatKhau.ShowDialog(this);
        }

        private void btnDangxuat_Click(object sender, EventArgs e)
        {
            DialogResult confirm = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
