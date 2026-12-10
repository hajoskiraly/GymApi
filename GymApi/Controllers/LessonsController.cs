using GymApi.Models;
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

        [HttpsPost("newLesson")]

        public async Task<IActionResult> NewLesson([FromBody] Lesson lesson)
        {
            if (lesson == null)
            {
                return BadRequest("Lesson is null.");
            }
            _context.Lessons.Add(lesson);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetLessonById), new { id = lesson.Id }, lesson);
        }
    }
}
