using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TmsApi.Application.DTOs;
using TmsApi.Application.Interfaces;
using TmsApi.Domain.Entities;
using TmsApi.Infrastructure.Persistence;

namespace TmsApi.Infrastructure.Services;

public class CourseService(TmsDbContext context) : ICourseService
{
    // --- Exercise 2 CQRS Method ---
    public async Task<Course?> GetByCodeAsync(string code, CancellationToken ct = default)
    {
        return await context.Courses
            .Include(c => c.Enrollments)
            .FirstOrDefaultAsync(c => c.Code == code, ct);
    }

    // --- Module 6 Pagination ---
    public async Task<PagedResponse<CourseResponseDto>> GetCoursesAsync(PagedRequest request, CancellationToken ct = default)
    {
        var page = request.Page;
        var pageSize = request.PageSize;

        var query = context.Courses
            .Include(c => c.Enrollments)
            .AsNoTracking();

        // ፍለጋ (Search) ካለ ማጣራት
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.ToLower();
            query = query.Where(c => c.Code.ToLower().Contains(search) || c.Title.ToLower().Contains(search));
        }

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(c => new CourseResponseDto(
                c.Id,
                c.Code,
                c.Title,
                c.MaxCapacity,
                c.Enrollments.Count)) // 5ኛው parameter (EnrollmentCount)
            .ToListAsync(ct);

        // 💡 Object Initializer በመጠቀም PagedResponse መፍጠር
        return new PagedResponse<CourseResponseDto>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<Course?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return await context.Courses
            .Include(c => c.Enrollments)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id, ct);
    }

    public async Task<bool> CodeExistsAsync(string code, CancellationToken ct = default)
    {
        return await context.Courses.AnyAsync(c => c.Code == code, ct);
    }

    public async Task<CourseResponseDto> CreateAsync(CreateCourseRequest request, CancellationToken ct = default)
    {
        var course = new Course
        {
            Code = request.Code,
            Title = request.Title,
            MaxCapacity = request.MaxCapacity
        };

        await context.Courses.AddAsync(course, ct);
        await context.SaveChangesAsync(ct);

        return new CourseResponseDto(
            course.Id,
            course.Code,
            course.Title,
            course.MaxCapacity,
            0); // አዲስ ለተፈጠረ ኮርስ EnrollmentCount = 0
    }
}