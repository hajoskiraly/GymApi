using GymApi.Models;
using GymApi.Models.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace GymApi.Controllers
{
    [Route("lessons")]
    public class  LessonsController : ControllerBase
    {
        public readonly GymdbContext _context;
        public LessonsController (GymdbContext context)
        {
            _context = context;
        }

        [HttpPost("newLesson")]

        public async Task<IActionResult> NewLesson([FromBody] NewLessonDto newLessonDto)
        {
            var lesson = new Lesson
            { 
                Name = newLessonDto.Name,
                Trainer = newLessonDto.Trainer,
                DurationMinutes = newLessonDto.DurationMinutes,
                Level = newLessonDto.Level
            };

            _context.Lessons.Add(lesson);
            await _context.SaveChangesAsync();

            return StatusCode(201, new { message = "felveve", result = lesson });
        }
    }
}
