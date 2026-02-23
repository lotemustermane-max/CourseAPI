using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CourseAPI.Data;
using CourseAPI.Models;
using CourseAPI.Models.DTOs.Teachers;
using AutoMapper;

namespace CourseAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeachersController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public TeachersController(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // GET: api/Teachers
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TeacherReadDto>>> GetTeachers()
        {
            var teachers = await _context.Teachers.ToListAsync();
            return Ok(_mapper.Map<IEnumerable<TeacherReadDto>>(teachers));
        }

        // GET: api/Teachers/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TeacherReadDto>> GetTeacher(int id)
        {
            var teacher = await _context.Teachers.FindAsync(id);

            if (teacher == null)
                return NotFound();

            return Ok(_mapper.Map<TeacherReadDto>(teacher));
        }

        // POST: api/Teachers
        [HttpPost]
        public async Task<ActionResult<TeacherReadDto>> PostTeacher(TeacherCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var teacher = _mapper.Map<Teacher>(dto);

            _context.Teachers.Add(teacher);
            await _context.SaveChangesAsync();

            var readDto = _mapper.Map<TeacherReadDto>(teacher);

            return CreatedAtAction(nameof(GetTeacher), new { id = teacher.Id }, readDto);
        }

        // PUT: api/Teachers/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTeacher(int id, TeacherUpdateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var teacher = await _context.Teachers.FindAsync(id);

            if (teacher == null)
                return NotFound();

            _mapper.Map(dto, teacher);

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Teachers/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTeacher(int id)
        {
            var teacher = await _context.Teachers.FindAsync(id);

            if (teacher == null)
                return NotFound();

            _context.Teachers.Remove(teacher);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
