using QLHocTapSinhVien.Models;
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
    public partial class frmAddEditTeachers : Form
    {
        private TeacherService teacherService;
        private string _maGV; 
        public frmAddEditTeachers(string maGV = null)
        {
            InitializeComponent();
            teacherService = new TeacherService();
            _maGV = maGV;

            LoadComboBoxes();

            if (_maGV == null)
            {
                this.Text = "Thêm mới Giảng viên";
                txtMaGiangVien.Text = "(Tự động)";
                txtMaGiangVien.ReadOnly = true; 
            }
            else
            {
                this.Text = "Cập nhật Giảng viên";
                txtMaGiangVien.ReadOnly = true;
            }
        }

        private void frmAddEditTeachers_Load(object sender, EventArgs e)
        {
            if (_maGV != null) 
            {
                if (!LoadTeacherData())
                {
                    MessageBox.Show("Không tìm thấy dữ liệu giảng viên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                }
            }
        }
        private void LoadComboBoxes()
        {
            cmbGioiTinh.Items.Add("Nam");
            cmbGioiTinh.Items.Add("Nữ");
            cmbGioiTinh.Items.Add("Khác");

            cmbBoMon.DataSource = teacherService.GetAllBoMon();
            cmbBoMon.DisplayMember = "tenbomon";
            cmbBoMon.ValueMember = "mabomon";
            cmbBoMon.SelectedIndex = -1;
        }

        private bool LoadTeacherData()
        {
            TeacherModel gv = teacherService.ADGetGiangVienDetails(_maGV);
            if (gv != null)
            {
                txtMaGiangVien.Text = gv.MaGV;
                txtHoTen.Text = gv.HoTen;
                cmbGioiTinh.SelectedItem = gv.GioiTinh;
                dtpNgaySinh.Value = gv.NgaySinh;
                txtEmail.Text = gv.Email;
                txtSDT.Text = gv.SoDienThoai;
                cmbBoMon.SelectedValue = gv.MaBoMon;
                return true;
            }
            return false;
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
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
                    MaGV = _maGV, 
                    HoTen = txtHoTen.Text.Trim(),
                    GioiTinh = cmbGioiTinh.SelectedItem.ToString(),
                    NgaySinh = dtpNgaySinh.Value,
                    Email = txtEmail.Text.Trim(),
                    SoDienThoai = txtSDT.Text.Trim(),
                    MaBoMon = cmbBoMon.SelectedValue.ToString(),
                };

                if (_maGV == null)
                {
                    teacherService.InsertTeacher(gv);
                }
                else
                {
                    teacherService.ADUpdateGiangVien(gv);
                }

                MessageBox.Show("Lưu thành công!");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu: " + ex.Message);
            }
        }
    }
}
