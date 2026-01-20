using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLHocTapSinhVien.Models
{
    public class StudentModel
    {
        public string MaSV { get; set; }
        public string HoTen { get; set; }
        public DateTime NgaySinh { get; set; }
        public string GioiTinh { get; set; }
        public string Khoa { get; set; }
        public string LopHoc { get; set; }
        public string MaLop { get; set; }
        public string ChuyenNganh { get; set; }
        public string BacDaoTao { get; set; }
        public string Email { get; set; }
        public string DienThoai { get; set; }
        public double DiemTB { get; set; }
        public string AnhDaiDien { get; set; }
    }
}
