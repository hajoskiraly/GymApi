using GymApi.Models;
using GymApi.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymApi.Controllers
{
    [Route("memberlessons")]
    [ApiController]
    public class MemberLessonController : ControllerBase
    {
        private readonly GymdbContext _context;

        public MemberLessonController(GymdbContext context)
        {
            _context = context;
        }

        [HttpPost("assignLesson")]
        public async Task<IActionResult> AssignLesson([FromBody] AssignRoleDto assignRoleDto)
        {
            try
            {
                var lesson = await _context.Lessons
                        .Include(l => l.Members)
                        .SingleOrDefaultAsync(l => l.Id == assignRoleDto.LessonId);
                var member = await _context.Members.FindAsync(assignRoleDto.MemberId);

                if (member is null || lesson is null)
                {
                    return StatusCode(404, new { message = "hibas member vagy lesson id" });

                }

                var isAlreadyAssigned = lesson.Members.Any(m => m.Id == assignRoleDto.MemberId);

                if (!isAlreadyAssigned)
                {
                    lesson.Members.Add(member);
                    await _context.SaveChangesAsync();

                    return Ok(new { message = "sikeres" });
                }
                return StatusCode(409, new { message = "mar van ilyen" });
            }
            catch (Exception Ex)
            {
                return BadRequest(new { message = Ex.Message });
            }
        }
        [HttpDelete("deleteMember")]
        public async Task<IActionResult> DeleteRole([FromBody] DeleteMemberDto deleteMemberDto)
        {
            var member = await _context.Members
                .Include(currentMember => currentMember.Lessons)
                .SingleOrDefaultAsync(currentMember => currentMember.Id == deleteMemberDto.MemberId);
            var lesson = await _context.Lessons.FindAsync(deleteMemberDto.LessonId);

            if (member is null || lesson is null)
            {
                return StatusCode(409,new { message = "A tag vagy az ora nincs" });
            }

            if (!member.Lessons.Remove(lesson))
            {
                return StatusCode(404, new { message = "A tag nincs ennel az oranaé" });
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = "torolve" });
        }
        [HttpGet("getMembersLessons")]
        public async Task<IActionResult> AllMemberAllLesson()
        {
            try
            {
                var members = await _context.Members
                    .Include(member => member.Lessons)
                    .Select(m => new
                    {
                        tag = m,
                        orak = m.Lessons
                    }).ToListAsync();
                if (members is null)
                {
                    return StatusCode(404,new { message = "Nincs tag vagy ora" });

                }
                return StatusCode(200, members);
            }

            catch (Exception Ex)
            {
                return StatusCode(409,new { message = Ex.Message });
            }
        }
        [HttpGet("memberAndLessons")]
        public async Task<IActionResult> MemberAndLessons([FromQuery] Guid id)
        {
            try
            {
                var member = await _context.Members.Include(m => m.Lessons)
                    .Select(m => new
                    {
                        m.Id,
                        Lessons = m.Lessons.ToList()
                    })
                    .FirstOrDefaultAsync(m => m.Id == id);
                if (member is null)
                {
                    return StatusCode(400,new { message = "nincs ilyen tag" });
                }

                return StatusCode(200,member);
            }
            catch (Exception Ex)
            {
                return StatusCode(409,new { message = Ex.Message });
            }
        }
    }
}
