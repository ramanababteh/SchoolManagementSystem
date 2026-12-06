namespace Core.DTOs.Sections
{
    public class SectionDto
    {
        public int Id { get; set; }
        public int AcademicYearId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int GradeLevel { get; set; }
        public string Hall { get; set; } = string.Empty;
        public int Capacity { get; set; }
    }
}
