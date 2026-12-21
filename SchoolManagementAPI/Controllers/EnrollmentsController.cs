using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.BL.DTOs.Enrollments;
using SchoolManagement.BL.Security;
using SchoolManagement.BL.Services;

namespace SchoolManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = AppRoles.Admin)]
    public class EnrollmentsController : ControllerBase
    {
        private readonly IEnrollmentService _enrollmentService;

        public EnrollmentsController(IEnrollmentService enrollmentService)
        {
            _enrollmentService = enrollmentService;
        }

        [HttpGet(Name = "Get All Enrollments")]

        public async Task<ActionResult<List<EnrollmentDto>>> GetAllEnrollments(CancellationToken ct)
        {
            return Ok(await _enrollmentService.GetAllEnrollments(ct));
        }

        [HttpPost(Name ="CreateEnrollment")]
        public async Task<ActionResult<EnrollmentDto>> Create(
        EnrollmentCreateDto dto, CancellationToken ct)
        {
            var created = await _enrollmentService.CreateAsync(dto, ct);
            return CreatedAtAction(nameof(GetById),
                new { enrollmentId = created.EnrollmentId }, created);
        }

        [HttpGet("{enrollmentId:int}", Name = "GetEnrollment")]
        public async Task<ActionResult<EnrollmentDto>> GetById(
            int enrollmentId, CancellationToken ct)
            => Ok(await _enrollmentService.GetByIdAsync(enrollmentId, ct));

        [HttpGet("{enrollmentId:int}/required-documents")]
        public async Task<ActionResult<List<EnrollmentDocumentDto>>> GetRequiredDocuments(
            int enrollmentId, CancellationToken ct)
            => Ok(await _enrollmentService.GetRequiredDocumentsAsync(enrollmentId, ct));

        [HttpGet("{enrollmentId:int}/uploaded-documents")]
        public async Task<ActionResult<List<EnrollmentDocumentDto>>> GetUploadedDocuments(
            int enrollmentId, CancellationToken ct)
            => Ok(await _enrollmentService.GetUploadedDocumentsAsync(enrollmentId, ct));

        [HttpGet("{enrollmentId:int}/readiness")]
        public async Task<ActionResult<EnrollmentReadinessDto>> GetReadiness(
            int enrollmentId, CancellationToken ct)
            => Ok(await _enrollmentService.GetReadinessAsync(enrollmentId, ct));

        [HttpGet("{enrollmentId:int}/documents/checklist")]
        public async Task<ActionResult<List<EnrollmentDocumentDto>>> GetDocumentChecklist(
    int enrollmentId, CancellationToken ct)
    => Ok(await _enrollmentService.GetDocumentChecklistAsync(enrollmentId, ct));
    }
}
