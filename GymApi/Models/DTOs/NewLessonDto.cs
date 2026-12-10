namespace GymApi.Models.DTOs
{
    public class NewLessonDto
    { 
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Trainer { get; set; } = null!;
        public int DurationMinutes { get; set; }
        public int Level { get; set; }
        public DateTime RegTime { get; set; }
    }
}
