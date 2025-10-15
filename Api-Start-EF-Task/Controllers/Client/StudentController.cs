using Api_Start_EF_Task.Data;
using Api_Start_EF_Task.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api_Start_EF_Task.Controllers.Client
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly AppDbContext _context;
        public StudentController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var response = await _context.Students.ToListAsync();
            return Ok(response);
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Student request)
        {
            await _context.Students.AddAsync(request);
            await _context.SaveChangesAsync();
            return Ok();
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] int id) 
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null) return NotFound();
            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
            return Ok();
        }
        [HttpGet]
        public async Task<IActionResult> Search([FromQuery] string search , [FromQuery] int? age)
        {
            var response = await _context.Students.Where(s => s.FullName.Contains(search) && s.Age>age)
                                              .ToListAsync();
            return Ok(response);
        }
    }
}
