using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TmsApi.Application.DTOs;
using TmsApi.Domain.Entities;

namespace TmsApi.Application.Interfaces;

public interface IEnrollmentService
{
    // --- Exercise 2 CQRS Methods ---
    Task<bool> ExistsAsync(int studentId, string courseCode, CancellationToken ct = default);
    Task AddAsync(Enrollment enrollment, CancellationToken ct = default);
    Task<List<Enrollment>> GetByStudentIdAsync(int studentId, CancellationToken ct = default);

    // --- Legacy M6 Methods (አስፈላጊ ከሆኑ) ---
    Task<EnrollmentResponseDto?> GetByIdAsync(int courseId, int id, CancellationToken ct = default);
    Task<EnrollmentResponseDto> CreateAsync(int courseId, EnrollStudentRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<EnrollmentResponseDto>> GetByCourseAsync(int courseId, CancellationToken ct = default);
}