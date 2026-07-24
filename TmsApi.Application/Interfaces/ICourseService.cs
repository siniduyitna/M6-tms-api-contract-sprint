using System.Threading;
using System.Threading.Tasks;
using TmsApi.Application.DTOs;
using TmsApi.Domain.Entities;

namespace TmsApi.Application.Interfaces;

public interface ICourseService
{
    // Exercise 2 CQRS Method
    Task<Course?> GetByCodeAsync(string code, CancellationToken ct = default);

    // Module 6 Controller Methods
    Task<PagedResponse<CourseResponseDto>> GetCoursesAsync(PagedRequest request, CancellationToken ct = default);
    Task<Course?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<bool> CodeExistsAsync(string code, CancellationToken ct = default);
    Task<CourseResponseDto> CreateAsync(CreateCourseRequest request, CancellationToken ct = default);
}