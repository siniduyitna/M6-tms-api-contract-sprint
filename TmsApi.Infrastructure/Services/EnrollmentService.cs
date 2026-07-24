using Microsoft.EntityFrameworkCore;
using TmsApi.Application.DTOs;
using TmsApi.Application.Interfaces;
using TmsApi.Domain.Entities;
using TmsApi.Infrastructure.Persistence;

namespace TmsApi.Infrastructure.Services;

public class EnrollmentService(TmsDbContext context) : IEnrollmentService
{
    // --- Exercise 2 CQRS Implementations ---
    public async Task<bool> ExistsAsync(int studentId, string courseCode, CancellationToken ct = default)
    {
        return await context.Enrollments
            .AnyAsync(e => e.StudentId == studentId && e.Course.Code == courseCode, ct);
    }

    public async Task AddAsync(Enrollment enrollment, CancellationToken ct = default)
    {
        await context.Enrollments.AddAsync(enrollment, ct);
        await context.SaveChangesAsync(ct);
    }

    public async Task<List<Enrollment>> GetByStudentIdAsync(int studentId, CancellationToken ct = default)
    {
        return await context.Enrollments
            .Include(e => e.Course)
            .Where(e => e.StudentId == studentId)
            .ToListAsync(ct);
    }

    // --- Legacy M6 Implementations ---
    public async Task<EnrollmentResponseDto?> GetByIdAsync(int courseId, int id, CancellationToken ct = default)
    {
        var enrollment = await context.Enrollments
            .FirstOrDefaultAsync(e => e.CourseId == courseId && e.Id == id, ct);

        if (enrollment is null) return null;

        return new EnrollmentResponseDto(enrollment.Id, enrollment.StudentId, enrollment.CourseId, enrollment.EnrolledAt);
    }

    public async Task<EnrollmentResponseDto> CreateAsync(int courseId, EnrollStudentRequest request, CancellationToken ct = default)
    {
        var enrollment = new Enrollment
        {
            CourseId = courseId,
            StudentId = request.StudentId,
            EnrolledAt = DateTime.UtcNow
        };

        await context.Enrollments.AddAsync(enrollment, ct);
        await context.SaveChangesAsync(ct);

        return new EnrollmentResponseDto(enrollment.Id, enrollment.StudentId, enrollment.CourseId, enrollment.EnrolledAt);
    }

    public async Task<IReadOnlyList<EnrollmentResponseDto>> GetByCourseAsync(int courseId, CancellationToken ct = default)
    {
        return await context.Enrollments
            .Where(e => e.CourseId == courseId)
            .Select(e => new EnrollmentResponseDto(e.Id, e.StudentId, e.CourseId, e.EnrolledAt))
            .ToListAsync(ct);
    }
}