using System.Collections.Generic;
using System.Threading.Tasks;
using IE3_P1.DTO.Courses;

namespace IE3_P1.Repositories
{
    public interface ICoursesRepository
    {
        Task<IEnumerable<CourseResponse>> GetAllAsync();
        Task<CourseResponse?> GetByIdAsync(int id);
        Task<CreateCourseResponse> CreateAsync(CreateCourseRequest dto);
        Task UpdateAsync(int id, UpdateCourseRequest dto);
        Task DeleteAsync(int id);
    }
}