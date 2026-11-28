using Microsoft.EntityFrameworkCore;
using IE3_P1.Data;
using IE3_P1.DTO.Courses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IE3_P1.Repositories
{
    public class CoursesRepository : ICoursesRepository
    {
        private readonly SqliteDbContext _context;

        public CoursesRepository(SqliteDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CourseResponse>> GetAllAsync()
        {
            return await _context.Courses
                .Select(c => new CourseResponse
                {
                    Id = c.Id,
                    Code = c.Code,
                    Title = c.Title,
                    Subject = c.Subject,
                    Credits = c.Credits
                })
                .ToListAsync();
        }

        public async Task<CourseResponse?> GetByIdAsync(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null) return null;

            return new CourseResponse
            {
                Id = course.Id,
                Code = course.Code,
                Title = course.Title,
                Subject = course.Subject,
                Credits = course.Credits
            };
        }

        public async Task<CreateCourseResponse> CreateAsync(CreateCourseRequest dto)
        {
            var entity = new Course
            {
                Code = dto.Code!,
                Title = dto.Title!,
                Subject = dto.Subject!,
                Credits = dto.Credits!
            };

            await _context.Courses.AddAsync(entity);
            await _context.SaveChangesAsync();

            return new CreateCourseResponse
            {
                Id = entity.Id,
                Code = entity.Code,
                Title = entity.Title,
                Subject = entity.Subject,
                Credits = entity.Credits
            };
        }

        public async Task UpdateAsync(int id, UpdateCourseRequest dto)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null) throw new KeyNotFoundException($"Course with Id {id} not found.");

            if (dto.Code != null) course.Code = dto.Code;
            if (dto.Title != null) course.Title = dto.Title;
            if (dto.Subject != null) course.Subject = dto.Subject;
            if (dto.Credits.HasValue) course.Credits = dto.Credits.Value;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null) throw new KeyNotFoundException($"Course with Id {id} not found.");

            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();
        }
    }
}