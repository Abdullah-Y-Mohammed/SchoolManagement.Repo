using Microsoft.AspNetCore.Http;
using SchoolManagement.BL.Common;
using System.Security.Claims;


namespace SchoolManagement.BL
{
    public interface ICurrentUser
    {
        int UserId { get; }
    }
}
