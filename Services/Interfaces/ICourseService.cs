using EduPath.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EduPath.Services
{
    /// <summary>
    /// Service abstraction for Course operations and business rules.
    /// </summary>
    public interface ICourseService
    {
        Task<List<CourseDto>> GetAllAsync();
        Task<CourseDto?> GetByIdAsync(int id);
        Task<CourseDto> CreateAsync(CreateCourseDto dto);
        Task<bool> UpdateAsync(int id, CreateCourseDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
