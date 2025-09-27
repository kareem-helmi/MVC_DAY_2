using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolApp.Data;
using SchoolApp.Models;

namespace SchoolApp.Controllers
{
    public class StudentController : Controller
    {
        private readonly SchoolContext _context;

        public StudentController(SchoolContext context)
        {
            _context = context;
        }

        // /Student/ShowAll
        public IActionResult ShowAll()
        {
            var students = _context.Students
                                   .Include(s => s.Department)
                                   .ToList();
            return View(students);
        }

        // /Student/ShowDetails/3
        public IActionResult ShowDetails(int id)
        {
            var student = _context.Students
                                  .Include(s => s.Department)
                                  .Include(s => s.StuCrsRes)
                                  .ThenInclude(r => r.Course)
                                  .FirstOrDefault(s => s.Id == id);

            if (student == null) return NotFound();

            return View(student);
        }
    }
}
