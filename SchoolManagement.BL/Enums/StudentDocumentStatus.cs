using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagement.BL.Enums
{
    public enum enStudentDocumentStatus : byte
    {
        NotSubmitted = 1,
        Pending = 2,
        Verified = 3,
        Rejected = 4
    }

}
