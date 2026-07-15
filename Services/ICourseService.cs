using System.Threading;
using System.Threading.Tasks;
using TmsApi1.Dtos; 

namespace TmsApi1.Services; 

public interface ICourseService
{
    Task<CourseResponseDto?> GetByIdAsync(int id, CancellationToken ct);
    Task<CourseResponseDto> CreateAsync(CreateCourseRequest request, CancellationToken ct);
    Task<bool> CodeExistsAsync(string code, CancellationToken ct);
    
    //  ለ Session 2 አዲስ የተጨመረ የፓጂኔሽን ውል (Contract)
    Task<PagedResponse<CourseResponseDto>> GetCoursesAsync(PagedRequest request, CancellationToken ct);
} 