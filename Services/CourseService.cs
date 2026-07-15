using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TmsApi.Data;
using TmsApi1.Dtos; 
using TmsApi.Entities;

namespace TmsApi1.Services; // ወደ TmsApi ተስተካክሏል

public class CourseService(TmsDbContext context, ILogger<CourseService> logger) : ICourseService
{
    // የኮርሱን መረጃ ከነተማሪዎቹ ብዛት (EnrollmentCount) ብቻ ነጥሎ ማውጫ
    public Task<CourseResponseDto?> GetByIdAsync(int id, CancellationToken ct) =>
        context.Courses
            .AsNoTracking()
            .Where(c => c.Id == id)
            .Select(c => new CourseResponseDto(
                c.Id, c.Code, c.Title, c.MaxCapacity, c.Enrollments.Count))
            .FirstOrDefaultAsync(ct);

    // አዲስ ኮርስ መመዝገቢያ
    public async Task<CourseResponseDto> CreateAsync(CreateCourseRequest request, CancellationToken ct)
    {
        var course = new Course
        {
            Code = request.Code,
            Title = request.Title,
            MaxCapacity = request.MaxCapacity
        };

        context.Courses.Add(course);
        await context.SaveChangesAsync(ct);

        logger.LogInformation("Created course {CourseId} ({Code})", course.Id, course.Code);

        return (await GetByIdAsync(course.Id, ct))!;
    }

    //  የኮርሱ ኮድ አስቀድሞ መኖሩን ማረጋገጫ (SELECT EXISTS)
    public Task<bool> CodeExistsAsync(string code, CancellationToken ct) =>
        context.Courses.AsNoTracking().AnyAsync(c => c.Code == code, ct);

    //  [Session 2] የኮርሶችን ዝርዝር በፓጂኔሽን፣ ማጣሪያ እና አሰላለፍ ማውጫ
    public async Task<PagedResponse<CourseResponseDto>> GetCoursesAsync(PagedRequest request, CancellationToken ct)
    {
        // TODO 1: Start with a no-tracking IQueryable<Course>
        IQueryable<Course> query = context.Courses.AsNoTracking();

        // TODO 2: If request.Search has a value, append a Where clause using ILike for PostgreSQL
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            string searchTerm = $"%{request.Search}%";
            query = query.Where(c => EF.Functions.ILike(c.Title, searchTerm) 
                                  || EF.Functions.ILike(c.Code, searchTerm));
        }

        // TODO 3: Count BEFORE paging (Produces 1st SQL statement: SELECT COUNT(*)) ቁጥሩን ከማካፈሉ በፊት አስቀድመህ ቁጠር skip/take
        var totalCount = await query.CountAsync(ct);
        
        // ተጠቃሚው ክፉ የ SQL ወይም የሊንክ ኮድ OrderBy ላይ እንዳይልክ የተፈቀዱትን ብቻ እንቀበላለን።
        // TODO 4: Apply OrderBy ( sorting Whitelist allowed columns and reject unknown values safely)
        query = request.OrderBy switch
        {
            "Code" => request.Descending ? query.OrderByDescending(c => c.Code) : query.OrderBy(c => c.Code),
            "MaxCapacity" => request.Descending ? query.OrderByDescending(c => c.MaxCapacity) : query.OrderBy(c => c.MaxCapacity),
            _ => request.Descending ? query.OrderByDescending(c => c.Title) : query.OrderBy(c => c.Title)
        };

        // TODO 5 & 6: Skip/Take then Select projection, and materialise (Produces 2nd SQL statement) ማካፈል እና መቅረጽ paging and projection
        var items = await query
            .Skip((request.Page - 1) * request.PageSize)//የተላለፉትን ገጾች ዝለል
            .Take(request.PageSize)//የአሁኑን ገጽ መጠን ብቻ ውሰድ
            .Select(c => new CourseResponseDto(
                c.Id, 
                c.Code, 
                c.Title, 
                c.MaxCapacity, 
                c.Enrollments.Count//በሜሞሪ ሳይሆን በ SQL ደረጃ Count ይደረጋል!
                ))
            .ToListAsync(ct);//ዳታቤዙ ላይ እውነተኛው ጥያቄ ይካሄዳል

        return new PagedResponse<CourseResponseDto>// ውጤቱን መልስ 
        {
            Items = items,
            TotalCount = totalCount,
            Page = request.Page,
            PageSize = request.PageSize
        };
    }
}