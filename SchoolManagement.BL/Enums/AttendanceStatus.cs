using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagement.BL.Enums
{
    public enum AttendanceStatus : byte
    {
        Present = 1,
        Absent = 2,
        Late = 3,
        Excused = 4
    }
}
