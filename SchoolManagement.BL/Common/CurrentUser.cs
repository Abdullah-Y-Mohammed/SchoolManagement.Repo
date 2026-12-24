using Microsoft.AspNetCore.Http;
using System.Security.Claims;


namespace SchoolManagement.BL.Common
{
    public interface ICurrentUser
    {
        int UserId { get; }
    }
}
