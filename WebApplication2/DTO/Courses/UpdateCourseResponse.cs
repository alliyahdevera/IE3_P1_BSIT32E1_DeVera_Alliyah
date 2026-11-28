namespace IE3_P1.DTO.Courses
{
    public class UpdateCourseResponse
    {
        public int Id { get; set; }
        public string Code { get; set; } = default!;
        public string Title { get; set; } = default!;
        public string Subject { get; set; } = default!;
        public decimal Credits { get; set; }
    }
}