using QLHocTapSinhVien.Models;
using QLHocTapSinhVien.Servies;
using QLHocTapSinhVien.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLHocTapSinhVien.Views.Forms
{
    public partial class frmEditTeachers : Form
    {
        private TeacherService teacherService;
        private string currentMaGV; 
        private string imagePath = null; 
        public frmEditTeachers(string magv)
        {
            InitializeComponent();
            teacherService = new TeacherService();
            currentMaGV = magv; 


            txtMaGiangVien.Text = currentMaGV;
            txtMaGiangVien.ReadOnly = true;

            cmbGioiTinh.Items.Add("Nam");
            cmbGioiTinh.Items.Add("Nữ");
            cmbGioiTinh.Items.Add("Khác");
        }

        private void frmEditTeachers_Load(object sender, EventArgs e)
        {
            LoadBoMonComboBox();
            LoadTeacherData();
        }
        private void LoadBoMonComboBox()
        {
            DataTable dt = teacherService.GetAllBoMon();
            cmbBoMon.DataSource = dt;
            cmbBoMon.DisplayMember = "tenbomon";
            cmbBoMon.ValueMember = "mabomon";
        }
        private void LoadTeacherData()
        {
            TeacherModel gv = teacherService.GetGiangVienDetails(currentMaGV);
            if (gv != null)
            {
                txtHoTen.Text = gv.HoTen;
                cmbGioiTinh.SelectedItem = gv.GioiTinh;
                dtpNgaySinh.Value = gv.NgaySinh;
                txtEmail.Text = gv.Email;
                txtSDT.Text = gv.SoDienThoai;
                cmbBoMon.SelectedValue = gv.MaBoMon; 

                if (!string.IsNullOrEmpty(gv.AnhDaiDien))
                {
                    picAnh.ImageLocation = gv.AnhDaiDien;
                    imagePath = gv.AnhDaiDien; 
                }
            }
            else
            {
                MessageBox.Show("Không tìm thấy thông tin giảng viên.");
                this.Close();
            }
        }
        private void btnChonAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog
            {
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp",
                Title = "Chọn ảnh đại diện"
            };

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                picAnh.ImageLocation = ofd.FileName;
                imagePath = ofd.FileName;
            }
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            bool isFormValid = true;

            isFormValid &= Validator.IsNotEmpty(txtHoTen, errorProvider1, "Họ tên không được để trống.");
            isFormValid &= Validator.HasSelection(cmbGioiTinh, errorProvider1, "Vui lòng chọn giới tính.");
            isFormValid &= Validator.IsDateInPastOrToday(dtpNgaySinh, errorProvider1, "Ngày sinh không hợp lệ.");
            isFormValid &= Validator.IsEmail(txtEmail, errorProvider1, "Email không đúng định dạng.");
            isFormValid &= Validator.IsPhoneNumber(txtSDT, errorProvider1, "SĐT phải là 10 số, bắt đầu bằng 0.");
            isFormValid &= Validator.HasSelection(cmbBoMon, errorProvider1, "Vui lòng chọn bộ môn.");

            if (!isFormValid)
            {
                MessageBox.Show("Dữ liệu nhập không hợp lệ. Vui lòng xem các cảnh báo màu đỏ.",
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; 
            }
            try
            {
                TeacherModel gv = new TeacherModel
                {
                    MaGV = currentMaGV,
                    HoTen = txtHoTen.Text.Trim(),
                    GioiTinh = cmbGioiTinh.SelectedItem.ToString(),
                    NgaySinh = dtpNgaySinh.Value,
                    Email = txtEmail.Text.Trim(),
                    SoDienThoai = txtSDT.Text.Trim(),
                    MaBoMon = cmbBoMon.SelectedValue.ToString(),
                    AnhDaiDien = this.imagePath
                };
                teacherService.UpdateGiangVien(gv);

                MessageBox.Show("Cập nhật thông tin thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK; 
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
