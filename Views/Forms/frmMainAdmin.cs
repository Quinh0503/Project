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
    public partial class frmMainAdmin : Form
    {
        private string _admin;
        private ADHome trangchu;
        private ADStudents adStudent;
        private ADTeachers adTeacher;
        private ADAccount adAccount;
        private ADSubject adSubject;
        private ADClass adClass;
        private ADStatistics adStatistics;
        public frmMainAdmin(string admin)
        {
            InitializeComponent();
            _admin = admin;
            trangchu = new ADHome();
            adStudent = new ADStudents();
            adTeacher = new ADTeachers();
            adAccount = new ADAccount();
            adSubject = new ADSubject();
            adClass = new ADClass();
            adStatistics = new ADStatistics();

        }
        private void ChangePanel(UserControl uc)
        {
            panelControl.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            panelControl.Controls.Add(uc);
        }

        private void frmMainAdmin_Load(object sender, EventArgs e)
        {
            ChangePanel(trangchu);
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            ChangePanel(trangchu);
        }

        private void btnAccount_Click(object sender, EventArgs e)
        {
            ChangePanel(adAccount);
        }

        private void btnStudent_Click(object sender, EventArgs e)
        {
            ChangePanel(adStudent);
        }

        private void btnTeacher_Click(object sender, EventArgs e)
        {
            ChangePanel(adTeacher);
        }

        private void btnSubject_Click(object sender, EventArgs e)
        {
            ChangePanel(adSubject);
        }

        private void btnClass_Click(object sender, EventArgs e)
        {
            ChangePanel(adClass);
        }

        private void btnStatistics_Click(object sender, EventArgs e)
        {
            ChangePanel(adStatistics);
        }

        private void btnDoimatKhau_Click(object sender, EventArgs e)
        {
            frmChangePass popupDoiMatKhau = new frmChangePass(_admin);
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
