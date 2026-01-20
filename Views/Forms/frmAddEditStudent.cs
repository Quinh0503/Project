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
    public partial class frmAddEditStudent : Form
    {
        private StudentService studentService;
        private ClassServies classServies;
        private string _maSV; 
        public frmAddEditStudent(string maSV = null)
        {
            InitializeComponent();
            studentService = new StudentService();
            classServies = new ClassServies();

            _maSV = maSV; 

            LoadComboBoxes();

            if (_maSV == null)
            {
                this.Text = "Thêm mới Sinh viên";
                txtMaSV.Text = "(Tự động)";
                txtMaSV.ReadOnly = true;
            }
            else
            {
                this.Text = "Cập nhật Sinh viên";
                txtMaSV.ReadOnly = true;
            }
        }
        private void frmAddEditStudent_Load(object sender, EventArgs e)
        {
            if (_maSV != null) 
            {
                if (!LoadStudentData()) 
                {
                    MessageBox.Show("Không tìm thấy dữ liệu sinh viên hoặc có lỗi xảy ra.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.DialogResult = DialogResult.Cancel; 
                    this.Close(); 
                }
            }
        }
        private void LoadComboBoxes()
        {
            cmbGioiTinh.Items.Add("Nam");
            cmbGioiTinh.Items.Add("Nữ");
            cmbGioiTinh.Items.Add("Khác");

            cmbLopHoc.DataSource = classServies.GetAllLop();
            cmbLopHoc.DisplayMember = "tenlop";
            cmbLopHoc.ValueMember = "malop";
        }
        private bool LoadStudentData()
        {
            try
            {
                StudentModel sv = studentService.GetStudentDetails(_maSV);
                if (sv != null)
                {
                    txtMaSV.Text = sv.MaSV;
                    txtHoTen.Text = sv.HoTen;
                    dtpNgaySinh.Value = sv.NgaySinh;
                    cmbGioiTinh.SelectedItem = sv.GioiTinh;
                    txtDienThoai.Text = sv.DienThoai;
                    txtEmail.Text = sv.Email;
                    cmbLopHoc.SelectedValue = sv.MaLop;
                    return true; 
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message, "Lỗi Service/SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false; 
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            bool isFormValid = true;
            isFormValid &= Validator.IsNotEmpty(txtHoTen, errorProvider1, "Họ tên không được để trống.");
            isFormValid &= Validator.IsNotEmpty(txtDienThoai, errorProvider1, "Số điện thoại không được để trống.");
            isFormValid &= Validator.IsEmail(txtEmail, errorProvider1, "Email không đúng định dạng.");
            isFormValid &= Validator.IsNotEmpty(txtEmail, errorProvider1, "Email không được để trống.");
            isFormValid &= Validator.HasSelection(cmbGioiTinh, errorProvider1, "Vui lòng chọn giới tính.");
            isFormValid &= Validator.HasSelection(cmbLopHoc, errorProvider1, "Vui lòng chọn lớp học.");

            if (!isFormValid)
            {
                MessageBox.Show("Dữ liệu nhập không hợp lệ. Vui lòng xem các cảnh báo màu đỏ.",
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; 
            }
            try
            {
                StudentModel sv = new StudentModel
                {
                    MaSV = _maSV, 
                    HoTen = txtHoTen.Text.Trim(), 
                    NgaySinh = dtpNgaySinh.Value,
                    GioiTinh = cmbGioiTinh.SelectedItem.ToString(),
                    DienThoai = txtDienThoai.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    MaLop = cmbLopHoc.SelectedValue.ToString()
                };

                if (_maSV == null)
                {
                    studentService.InsertStudent(sv);
                }
                else
                {
                    studentService.ADUpdateStudent(sv);
                }
                this.DialogResult = DialogResult.OK; 
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
