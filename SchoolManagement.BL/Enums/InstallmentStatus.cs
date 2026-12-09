using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagement.BL.Enums
{
    public enum enInstallmentStatus : byte
    {
        Unpaid = 1,
        PartiallyPaid = 2,
        Paid = 3
    }
}
