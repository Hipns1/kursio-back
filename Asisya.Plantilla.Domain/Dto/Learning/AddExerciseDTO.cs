namespace Asisya.Plantilla.Domain.Dto.Learning
{
    public class AddExerciseDTO
    {
        public int PhaseOrder { get; set; }
        public string ExerciseType { get; set; }
        public string Question { get; set; }
        public string? Code { get; set; }
        public string[]? Options { get; set; }
        public int? Correct { get; set; }
        public string[]? Keywords { get; set; }
        public string[]? Blanks { get; set; }
        public string Explanation { get; set; }
    }
}
