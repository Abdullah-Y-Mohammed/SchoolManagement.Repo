using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.BL.DTOs.EnrollmentDocuments;
using SchoolManagement.BL.Security;
using SchoolManagement.BL.Services;
using SchoolManagementAPI.Models;

namespace SchoolManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = AppRoles.Admin)]
    public class StudentDocumentsController(IStudentDocumentService service) : ControllerBase
    {
        [HttpGet(Name ="GetAllStudentDocuments")]
        public async Task<ActionResult<List<StudentDocumentDto>>> GetAll(
            int studentId, CancellationToken ct)
            => Ok(await service.GetAllByStudentIdAsync(studentId, ct));

        [HttpGet("{documentId:int}", Name = "GetStudentDocumentById")]
        public async Task<ActionResult<StudentDocumentDto>> GetById(
            int studentId, int documentId, CancellationToken ct)
            => Ok(await service.GetByIdAsync(studentId, documentId, ct));

        [HttpPost(Name = "UploadStudentDocument")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(6 * 1024 * 1024)] // 5MB للملف + هامش للـ multipart
        public async Task<ActionResult<StudentDocumentDto>> Upload(
    int studentId, [FromForm] StudentDocumentUploadRequest request, CancellationToken ct)
        {
            await using var stream = request.File.OpenReadStream();

            var dto = new StudentDocumentUploadDto(
                request.DocumentTypeId!.Value,
                stream,
                request.File.FileName,
                request.File.Length,
                request.Notes);

            var created = await service.UploadAsync(studentId, dto, ct);
            return CreatedAtAction(nameof(GetById),
                new { studentId, documentId = created.StudentDocumentId }, created);
        }

        [HttpPut("{documentId:int}/review", Name = "ReviewStudentDocument")]
        public async Task<ActionResult<StudentDocumentDto>> Review(
            int studentId, int documentId, StudentDocumentReviewDto dto, CancellationToken ct)
            => Ok(await service.ReviewAsync(studentId, documentId, dto, ct));

        [HttpGet("{documentId:int}/downloadfile", Name = "DownloadStudentDocumentFile")]
        public async Task<IActionResult> DownloadFile(
            int studentId, int documentId, CancellationToken ct)
        {
            var file = await service.GetFileAsync(studentId, documentId, ct);
            return File(file.Content, file.ContentType, file.DownloadName);
        }
    }
}
