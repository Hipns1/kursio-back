namespace Asisya.Plantilla.Domain.Dto.Learning
{
    public class StudentLoginResult
    {
        public string AccessToken { get; set; }
        public long StudentId { get; set; }
        public string Name { get; set; }
        public List<long> AllowedCourseIds { get; set; } = new();
    }
}
