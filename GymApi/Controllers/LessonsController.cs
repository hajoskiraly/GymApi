using GymApi.Models;
using GymApi.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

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

        [HttpGet("AllLessons")]
        public async Task<IActionResult> AllLessons()
        {
            var lessons = await _context.Lessons.ToListAsync();
            if (lessons is null)
            {
                return StatusCode(400, new { message = "ures" });
            }
            return StatusCode(200, new {message ="megvan", result = lessons});
        }
        [HttpGet("byId")]
        public async Task<IActionResult> LessonById([FromQuery]Guid id)
        {
            var lesson = await _context.Lessons.FindAsync(id);
            if (lesson is null)
            {
                return NotFound(new { message = "nincs talalat" });
            }

            return Ok(lesson);
        }

        [HttpPut("byId")]
        public async Task<IActionResult> UpdateLesson([FromQuery] Guid id, [FromBody] UpdatedLessonDto updatedLessonDto)
        {
            var lesson = await _context.Lessons.FirstOrDefaultAsync(u => u.Id ==id);
            if (lesson is null)
            {
                return StatusCode(404,new { message = "nincs talalat" });
            }
            else if (lesson is not null) {
            lesson.Name = updatedLessonDto.Name;
            lesson.Trainer = updatedLessonDto.Trainer;
            lesson.DurationMinutes = updatedLessonDto.DurationMinutes;
            lesson.Level = updatedLessonDto.Level;
            }
            await _context.SaveChangesAsync();
            return StatusCode(200, new { message = "megvan", result = lesson });
        }
        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteLesson([FromQuery] DeleteMemberDto deleteMemberDto)
        {
            try
            {
                var member = await _context.Members
                    .Include(m => m.Lessons)
                    .SingleOrDefaultAsync(m => m.Id == deleteMemberDto.MemberId);
                var lesson = await _context.Lessons
                    .Include(l => l.Members)
                    .SingleOrDefaultAsync(l => l.Id == deleteMemberDto.LessonId);


                if (member is null || lesson is null)
                {
                    return StatusCode(404, new { message = "hibas member vagy lesson id" });
                }
                var isValid = member.Lessons.Any(l => l.Id == deleteMemberDto.LessonId);

                if (isValid)
                {
                    member.Lessons.Remove(lesson);
                    await _context.SaveChangesAsync();
                    return StatusCode(200,new { message = "sikeres" });
                }
                return StatusCode(404,new {message = "nincs ilyen" });
            }
            catch (Exception Ex)
            {
                return StatusCode(409,new { message = Ex.Message });
            }
            
            }
        [HttpGet("allmemberlessons")]
        public async Task<IActionResult> GetAllMemberLessons([FromQuery] Guid memberId)
        {
            var member = await _context.Members
                .Include(m => m.Lessons)
                .SingleOrDefaultAsync(m => m.Id == memberId);

            if (member is null)
            {
                return StatusCode(404,new { message = "nincs ilyen tag" });
            }

            return StatusCode(200,member.Lessons);
        }
    }
}
