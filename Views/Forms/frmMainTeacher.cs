using QLHocTapSinhVien.Views.UserControls;
using QLHocTapSinhVien.Models;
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
    public partial class frmMainTeacher : Form
    {
        private string _magv;
        private GVTrangChu _trangchu;
        private GVBoMonDay _bomonday;
        private GVBangDiem _bangdiem;
        private GVThongKeKQ _thongkekq;
        public frmMainTeacher(string magv)
        {
            InitializeComponent();
            _magv = magv;
            _trangchu = new GVTrangChu(_magv);
            _bomonday = new GVBoMonDay(_magv);
            _bangdiem = new GVBangDiem(_magv);
            _thongkekq = new GVThongKeKQ(_magv);
        }
        private void LoadUserControl(UserControl uc)
        {
            panelMain.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            panelMain.Controls.Add(uc);
            uc.BringToFront();
        }

        private void frmMainTeacher_Load(object sender, EventArgs e)
        {
            LoadUserControl(_trangchu);
        }

        private void btnTrangchu_Click(object sender, EventArgs e)
        {
            LoadUserControl(_trangchu);
        }

        private void btnBomonday_Click(object sender, EventArgs e)
        {
            LoadUserControl(_bomonday);
        }

        private void btnBangdiemSV_Click(object sender, EventArgs e)
        {
            LoadUserControl(_bangdiem);
        }

        private void btnThongkeKQ_Click(object sender, EventArgs e)
        {
            LoadUserControl(_thongkekq);
        }

        private void btnDoimatKhau_Click(object sender, EventArgs e)
        {
            frmChangePass popupDoiMatKhau = new frmChangePass(_magv);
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
