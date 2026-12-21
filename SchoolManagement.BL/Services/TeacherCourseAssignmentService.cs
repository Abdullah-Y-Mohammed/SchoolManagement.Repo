using Microsoft.EntityFrameworkCore;
using SchoolManagement.BL.Common;
using SchoolManagement.BL.DTOs.TeacherAssignment;
using SchoolManagement.DAL.Data;
using SchoolManagement.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagement.BL.Services
{
   public interface ITeacherCourseAssignmentService
    {
        Task<List<TeacherCourseAssignmentDTO>> GetAllTeachersAssignmentInCourses(CancellationToken ct = default);
        Task<TeacherCourseAssignmentDTO> CreateTeacherAssignment(CreateTeacherCourseAssignmentDTO dto, CancellationToken ct = default);
        Task<TeacherCourseAssignmentDTO> UpdateTeacherAssignment(int AssignmentId,UpdateTeacherCourseAssignmentDTO dto, CancellationToken ct = default);
        Task<TeacherCourseAssignmentDTO> GetTeacherAssignmentById(int AssignmentId,CancellationToken ct = default);
        Task DeleteTeacherAssignmentById(int AssignmentId, CancellationToken ct = default);

    }


    public class TeacherCourseAssignmentService : ITeacherCourseAssignmentService
    {
        private readonly SchoolDbContext _context;
        private readonly ICurrentUser _current;

        public TeacherCourseAssignmentService(SchoolDbContext context,ICurrentUser current)
        {
            _context = context;
            _current = current;
        }

        public async Task<List<TeacherCourseAssignmentDTO>> GetAllTeachersAssignmentInCourses(CancellationToken ct = default)
        {
            return await _context.TeacherCourseAssignments
                .Select(TeacherCourseAssignmentDTO.Projection)
                .ToListAsync(ct);
        }

        public async Task<TeacherCourseAssignmentDTO> CreateTeacherAssignment(CreateTeacherCourseAssignmentDTO dto,
            CancellationToken ct = default)
        {
            var teacherID = dto.TeacherId ?? throw AppException.BadRequest("TeacherId is required");
            var courseofferingID = dto.CourseOfferingId ?? throw AppException.BadRequest("CourseOfferingId is required");

            var IsteacherExist = await _context.Teachers.AnyAsync(t=>t.TeacherId == teacherID,ct);
            var IscourseofferingExist = await _context.CourseOfferings.AnyAsync(c=>c.CourseOfferingId == courseofferingID,ct);

            if (!IsteacherExist)
            {
                throw AppException.NotFound($"Teacher with {teacherID} is not found");
            }
            if (!IscourseofferingExist)
            {
                throw AppException.NotFound($"Courseoffering with {courseofferingID} is not found");
            }

            var IsTeacherAssignmentExist = await _context.TeacherCourseAssignments
                .AnyAsync(t => t.TeacherId == teacherID && t.CourseOfferingId == courseofferingID,ct);

            if (IsTeacherAssignmentExist)
            {
                throw AppException.BadRequest("Teacher and Course offeirng is already exist");
            }

            var TeacherAssignment = new TeacherCourseAssignment
            {
                TeacherId = teacherID,
                CourseOfferingId = courseofferingID,
                CreatedByUserId = _current.UserId
            };

            _context.TeacherCourseAssignments.Add(TeacherAssignment);
            await _context.SaveChangesAsync(ct);
            return await GetTeacherAssignmentById(TeacherAssignment.TeacherCourseAssignmentId,ct);
        }

        public async Task<TeacherCourseAssignmentDTO> GetTeacherAssignmentById(int AssignmentId, CancellationToken ct = default)
        {
            return await _context.TeacherCourseAssignments
                .Select(TeacherCourseAssignmentDTO.Projection)
                .FirstOrDefaultAsync(t=>t.TeacherCourseAssignmentId == AssignmentId,ct)??
                throw AppException.NotFound("This Assignment is not found");
        }

        public async Task<TeacherCourseAssignmentDTO> UpdateTeacherAssignment(int AssignmentId,
            UpdateTeacherCourseAssignmentDTO dto, CancellationToken ct = default)
        {
            var TeacherAssignment = await _context.TeacherCourseAssignments
                .FirstOrDefaultAsync(t=>t.TeacherCourseAssignmentId == AssignmentId,ct)??
                throw AppException.NotFound("This Assignment is not found");

            TeacherAssignment.TeacherId = dto.TeacherId;
            TeacherAssignment.CourseOfferingId = dto.CourseOfferingId;

            await _context.SaveChangesAsync(ct);
            return await GetTeacherAssignmentById(TeacherAssignment.TeacherCourseAssignmentId, ct);
        }

        public async Task DeleteTeacherAssignmentById(int AssignmentId, CancellationToken ct = default)
        {
            var TeacherAssignment = await _context.TeacherCourseAssignments
                .FirstOrDefaultAsync(t => t.TeacherCourseAssignmentId == AssignmentId, ct) ??
                throw AppException.NotFound("This Assignment is not found");

            _context.TeacherCourseAssignments.Remove(TeacherAssignment);
            await _context.SaveChangesAsync(ct);
        }
    }
}
