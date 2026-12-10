namespace GymApi.Models.DTOs
{
    public class DeleteMemberDto
    {
        public Guid MemberId { get; set; }
        public Guid LessonId { get; set; }
    }
}
