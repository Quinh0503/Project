using QLHocTapSinhVien.Servies;
using QLHocTapSinhVien.Utilities;
using QLHocTapSinhVien.Views.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLHocTapSinhVien.Views.Forms
{
    public partial class Login : Form
    {
        private UserService userService = new UserService();
        private int failedLoginAttempts = 0;
        private DateTime lockEndTime;
        private Timer lockTimer;
        private Dictionary<string, Tuple<string, DateTime>> otpStorage = new Dictionary<string, Tuple<string, DateTime>>();
        public Login()
        {
            InitializeComponent();
            SetPlaceholder(txtUsername, "username");
            SetPlaceholder(txtPassword, "password");
        }
        private void SetPlaceholder(TextBox textBox, string placeholder)
        {
            textBox.Text = placeholder;
            textBox.ForeColor = Color.Gray;
            textBox.Enter += (sender, e) => RemovePlaceholder(textBox, placeholder);
            textBox.Leave += (sender, e) => AddPlaceholder(textBox, placeholder);
            if (textBox == txtPassword)
            {
                textBox.PasswordChar = '\0';
            }
        }

        private void RemovePlaceholder(TextBox textBox, string placeholder)
        {
            if (textBox.Text == placeholder)
            {
                textBox.Text = "";
                textBox.ForeColor = Color.Black;
                if (textBox == txtPassword)
                {
                    textBox.PasswordChar = '●';
                }
            }
        }

        private void AddPlaceholder(TextBox textBox, string placeholder)
        {
            if (string.IsNullOrWhiteSpace(textBox.Text))
            {
                textBox.Text = placeholder;
                textBox.ForeColor = Color.Gray;
                if (textBox == txtPassword)
                {
                    textBox.PasswordChar = '\0';
                }
            }
        }

        private void picHidePassword_Click(object sender, EventArgs e)
        {
            if (txtPassword.Text != "password")
            {
                txtPassword.PasswordChar = '●';
                picHidePassword.Visible = false;
                picShowPassword.Visible = true;
            }
        }

        private void picShowPassword_Click(object sender, EventArgs e)
        {
            if (txtPassword.Text != "password")
            {
                txtPassword.PasswordChar = '\0';
                picShowPassword.Visible = false;
                picHidePassword.Visible = true;
            }
        }

        private void linkLabQuenMK_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            panelLaylaiMK.Visible = true;
        }

        private void picExitQuenMatKhau_Click(object sender, EventArgs e)
        {
            panelLaylaiMK.Visible = false;
        }

        private void btnDangnhap_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            string hashedPassword = HashPass.HashPassword(password);

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            List<string> userResult = null;

            try
            {
                userResult = userService.ValidateUser(username, hashedPassword);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối CSDL: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (userResult != null && userResult.Count == 3)
            {
                string userID_from_db = userResult[0];
                string role_from_db = userResult[1];
                string status_from_db = userResult[2];

                if (status_from_db.Trim().Equals("Bị khóa", StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Tài khoản này đã bị Quản trị viên khóa vĩnh viễn.", "Tài khoản bị khóa", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return; // Dừng_lại, không_cho_đăng_nhập
                }
                else
                {
                    this.Hide();
                    failedLoginAttempts = 0;

                    // Phân quyền
                    switch (role_from_db)
                    {
                        case "SinhVien":
                            frmMainStudent studentForm = new frmMainStudent(userID_from_db);
                            studentForm.ShowDialog();
                            break;
                        case "GiangVien":
                            frmMainTeacher teacherForm = new frmMainTeacher(userID_from_db);
                            teacherForm.ShowDialog();
                            break;
                        case "Admin":
                            frmMainAdmin adminForm = new frmMainAdmin(userID_from_db);
                            adminForm.ShowDialog();
                            break;

                        default:
                            MessageBox.Show("Vai trò không được hỗ trợ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            break;
                    }
                    txtPassword.Text = "";
                    this.Show();
                }
                    
            }
            else
            {
                failedLoginAttempts++;
                MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!", "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                if (failedLoginAttempts >= 3)
                {
                    LockAccount();
                    MessageBox.Show("Bạn đã nhập sai 3 lần. Tài khoản bị khóa trong 1 phút.", "Tài khoản bị khóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void LockAccount()
        {
            lockEndTime = DateTime.Now.AddMinutes(1);
            btnDangnhap.Enabled = false;
            failedLoginAttempts = 0;

            lockTimer = new Timer();
            lockTimer.Interval = 1000;
            lockTimer.Tick += LockTimer_Tick;
            lockTimer.Start();
        }
        private void LockTimer_Tick(object sender, EventArgs e)
        {
            TimeSpan remainingTime = lockEndTime - DateTime.Now;
            if (remainingTime.TotalSeconds <= 0)
            {
                lockTimer.Stop();
                btnDangnhap.Enabled = true;
                btnDangnhap.Text = "Đăng nhập";
            }
            else
            {
                btnDangnhap.Text = $"Đợi {remainingTime.Minutes:D2}:{remainingTime.Seconds:D2}";
            }
        }
        private string GenerateOTP()
        {
            Random random = new Random();
            return random.Next(100000, 999999).ToString();
        }
        private bool SendEmail(string toEmail, string subject, string body)
        {
            try
            {
                string fromEmail = "diema448@gmail.com";
                string fromPassword = "gyykaypfhslrkvew";

                using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
                {
                    smtp.Credentials = new NetworkCredential(fromEmail, fromPassword);
                    smtp.EnableSsl = true;

                    MailMessage mail = new MailMessage();
                    mail.From = new MailAddress(fromEmail);
                    mail.To.Add(toEmail);
                    mail.Subject = subject;
                    mail.Body = body;
                    mail.IsBodyHtml = false;

                    smtp.Send(mail);
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi gửi email: " + ex.Message);
                return false;
            }
        }

        private void BtnGui_Click(object sender, EventArgs e)
        {
            string email = txtForgotEmail.Text.Trim();
            if (string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Vui lòng nhập email đã đăng ký!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            bool emailExists = false;
            try
            {
                emailExists = userService.CheckEmailExists(email);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi CSDL: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!emailExists)
            {
                MessageBox.Show("Email này không tồn tại trong hệ thống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string otpCode = GenerateOTP();
            DateTime expiryTime = DateTime.Now.AddMinutes(5);
            otpStorage[email] = Tuple.Create(otpCode, expiryTime);

            bool isSent = SendEmail(email, "Mã OTP đặt lại mật khẩu", $"Mã OTP của bạn là: {otpCode}. Hết hạn sau 5 phút.");
            if (isSent)
            {
                MessageBox.Show("Mã OTP đã được gửi tới email của bạn.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Gửi email thất bại. Vui lòng thử lại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnXacthuc_Click(object sender, EventArgs e)
        {
            string email = txtForgotEmail.Text.Trim();
            string enteredOtp = txtOTP.Text.Trim();
            if (!otpStorage.ContainsKey(email))
            {
                MessageBox.Show("OTP không tồn tại hoặc đã hết hạn.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            var otpData = otpStorage[email];
            if (DateTime.Now > otpData.Item2)
            {
                otpStorage.Remove(email);
                MessageBox.Show("OTP đã hết hạn. Vui lòng yêu cầu mã mới.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (otpData.Item1 != enteredOtp)
            {
                MessageBox.Show("OTP không đúng. Vui lòng thử lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            MessageBox.Show("Xác thực OTP thành công. Vui lòng nhập mật khẩu mới.");
            txtNewPassword.Enabled = true;
            BtnLuuQuenmatkhau.Enabled = true;
        }

        private void BtnLuuQuenmatkhau_Click(object sender, EventArgs e)
        {
            string email = txtForgotEmail.Text.Trim();
            string newPassword = txtNewPassword.Text.Trim();

            if (string.IsNullOrEmpty(newPassword))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu mới.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string hashedPass = HashPass.HashPassword(newPassword);

            try
            {
                int rowsAffected = userService.UpdatePasswordByEmail(email, hashedPass);

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Mật khẩu đã được cập nhật thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    otpStorage.Remove(email);
                    panelLaylaiMK.Visible = false;
                }
                else
                {
                    MessageBox.Show("Cập nhật thất bại. Không tìm thấy email tương ứng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật mật khẩu: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
