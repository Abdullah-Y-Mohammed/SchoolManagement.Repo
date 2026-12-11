using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.BL.DTOs.Fees;
using SchoolManagement.BL.Services;

namespace SchoolManagementAPI.Controllers;

[ApiController]
[Route("api/enrollments/{enrollmentId:int}/fee")]
[Authorize(Roles = "Admin")]
public class FeesController(IFeeService feeService) : ControllerBase
{
    [HttpGet(Name = "GetFeeByEnrollmentId")]
    public async Task<ActionResult<FeeDto>> Get(int enrollmentId, CancellationToken ct)
        => Ok(await feeService.GetByEnrollmentIdAsync(enrollmentId, ct));
}