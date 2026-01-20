using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLHocTapSinhVien.Models
{
    public class DashboardStatsModel
    {
        public int TotalStudents { get; set; }
        public int TotalTeachers { get; set; }
        public int TotalCourseSections { get; set; }
        public string CurrentSemester { get; set; }
    }
}
