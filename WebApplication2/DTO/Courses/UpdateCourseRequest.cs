using System.ComponentModel.DataAnnotations;

namespace IE3_P1.DTO.Courses
{
    public class UpdateCourseRequest
    {
        public int Id { get; set; }

        [StringLength(10, MinimumLength = 3)]
        public string? Code { get; set; }

        [StringLength(200)]
        public string? Title { get; set; }

        [StringLength(100)]
        public string? Subject { get; set; }

        [Range(0.5, 6.0)]
        public decimal? Credits { get; set; }
    }
}