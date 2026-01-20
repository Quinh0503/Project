using QLHocTapSinhVien.Models;
using QLHocTapSinhVien.Servies;
using QLHocTapSinhVien.Utilities;
using System;
using System.Data; 
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace QLHocTapSinhVien.Views.Forms
{
    public partial class frmEditStudent : Form
    {
        private StudentModel _currentStudent;
        private string imagePath = null;

        public frmEditStudent(StudentModel studentToEdit)
        {
            InitializeComponent();
            _currentStudent = studentToEdit;
        }

        private void frmEditStudent_Load(object sender, EventArgs e)
        {
            if (_currentStudent == null)
            {
                MessageBox.Show("Không có dữ liệu sinh viên để tải.");
                this.Close();
                return;
            }

            txtMaSV.Text = _currentStudent.MaSV;
            txtHoTen.Text = _currentStudent.HoTen;
            dtpNgaySinh.Value = _currentStudent.NgaySinh;
            txtDienThoai.Text = _currentStudent.DienThoai;
            txtEmail.Text = _currentStudent.Email;

            cmbGioiTinh.Items.Clear();
            cmbGioiTinh.Items.AddRange(new string[] { "Nam", "Nữ", "Khác" });
            cmbGioiTinh.SelectedItem = _currentStudent.GioiTinh;

            cmbBacDaoTao.Items.Clear();
            cmbBacDaoTao.Items.AddRange(new string[] { "Đại học", "Cao đẳng", "Sau đại học" });
            cmbBacDaoTao.SelectedItem = _currentStudent.BacDaoTao;

            try
            {
                ClassServies lopService = new ClassServies();
                DataTable dtLop = lopService.GetAllLop(); 

                if (dtLop != null && dtLop.Rows.Count > 0)
                {
                    cmbLopHoc.DataSource = dtLop;
                    cmbLopHoc.DisplayMember = "tenlop";
                    cmbLopHoc.ValueMember = "malop";
                    cmbLopHoc.SelectedValue = _currentStudent.MaLop;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load danh sách lớp: " + ex.Message);
            }

            if (!string.IsNullOrEmpty(_currentStudent.AnhDaiDien))
            {
                string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
                string fullPath = Path.Combine(baseDirectory, _currentStudent.AnhDaiDien);

                if (File.Exists(fullPath))
                {
                    picAnhDaiDien.Image = Image.FromFile(fullPath);
                    picAnhDaiDien.SizeMode = PictureBoxSizeMode.Zoom;
                }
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
            isFormValid &= Validator.IsPhoneNumber(txtDienThoai, errorProvider1, "SĐT phải là 10 số, bắt đầu bằng 0.");

            if (cmbLopHoc.SelectedValue == null) 
            {
                errorProvider1.SetError(cmbLopHoc, "Vui lòng chọn lớp học.");
                isFormValid = false;
            }
            isFormValid &= Validator.HasSelection(cmbBacDaoTao, errorProvider1, "Vui lòng chọn bậc đào tạo.");

            if (!isFormValid)
            {
                MessageBox.Show("Dữ liệu nhập không hợp lệ. Vui lòng xem các cảnh báo màu đỏ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                StudentModel sv = new StudentModel
                {
                    MaSV = _currentStudent.MaSV,
                    HoTen = txtHoTen.Text.Trim(),
                    GioiTinh = cmbGioiTinh.SelectedItem.ToString(),
                    NgaySinh = dtpNgaySinh.Value,
                    Email = txtEmail.Text.Trim(),
                    DienThoai = txtDienThoai.Text.Trim(),
                    MaLop = cmbLopHoc.SelectedValue.ToString(),
                    LopHoc = cmbLopHoc.Text,

                    BacDaoTao = cmbBacDaoTao.SelectedItem.ToString(),
                    AnhDaiDien = !string.IsNullOrEmpty(this.imagePath) ? this.imagePath : _currentStudent.AnhDaiDien
                };

                StudentService studentService = new StudentService();
                bool result = studentService.UpdateStudent(sv);

                if (result)
                {
                    MessageBox.Show("Cập nhật thông tin thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Cập nhật thất bại. Vui lòng kiểm tra lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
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

        private void btnDoiAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog
            {
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp",
                Title = "Chọn ảnh đại diện"
            };

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                picAnhDaiDien.ImageLocation = ofd.FileName;
                picAnhDaiDien.SizeMode = PictureBoxSizeMode.Zoom;
                imagePath = ofd.FileName;
            }
        }
    }
}