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

        [HttpPost("add")]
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
                return Conflict(new { message = "mar van ilyen" });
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
                return NotFound(new { message = "A tag vagy az ora nincs" });
            }

            if (!member.Lessons.Remove(lesson))
            {
                return Conflict(new { message = "A tag nincs ennel az oranaé" });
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
                    return NotFound(new { message = "Nincs tag vagy ora" });

                }
                return Ok(members);
            }

            catch (Exception Ex)
            {
                return BadRequest(new { message = Ex.Message });
            }
        }
        [HttpGet("memberAndLessons")]
        

    }
}
