using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLHocTapSinhVien.Models
{
    public class SubjectModel
    {
        public string MaMon { get; set; }
        public string TenMon { get; set; }
        public int SoTinChi { get; set; }
        public int SoTietLT { get; set; }
        public int SoTietTH { get; set; }
    }
    public class MonHocModel
    {
        public string MaMon { get; set; }
        public string TenMon { get; set; }
        public int SoTinChi { get; set; }
        public int SoTiet_LT { get; set; }
        public int SoTiet_TH { get; set; }
        public string TenBoMon { get; set; }
        public string TenKhoa { get; set; }
        public string Mabomon { get; set; }

    }
}
