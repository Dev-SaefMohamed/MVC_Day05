using Microsoft.AspNetCore.Mvc;
using MvcPracticeDay02.Data;
using MvcPracticeDay02.Models;
using MvcPracticeDay02.ViewModels;
using System.Linq;

namespace MvcPracticeDay02.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DepartmentController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1) ShowAll
        public IActionResult ShowAll()
        {
            var depts = _context.Departments.ToList();
            return View(depts);
        }

        // 2) ShowDetails
        public IActionResult ShowDetails(int id)
        {
            var dept = _context.Departments
                               .FirstOrDefault(d => d.Id == id);
            if (dept == null) return NotFound();
            return View(dept);
        }

        // 3) Add GET
        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        // 3) Add POST
        [HttpPost]
        public IActionResult Add(Department dept)
        {
            if (ModelState.IsValid)
            {
                _context.Departments.Add(dept);
                _context.SaveChanges();
                return RedirectToAction("ShowAll");
            }
            return View(dept);
        }

        // ViewModel Task
        public IActionResult DepartmentWithStudents(int id)
        {
            var dept = _context.Departments
                               .FirstOrDefault(d => d.Id == id);

            if (dept == null) return NotFound();

            var students = dept.Students
                               .Where(s => DateTime.Now.Year - s.BirthDate.Year > 25)
                               .Select(s => s.Name)
                               .ToList();

            var vm = new DepartmentDetailsVM
            {
                DepartmentName = dept.Name,
                StudentsAbove25 = students,
                DepartmentState = dept.Students.Count > 50 ? "Main" : "Branch"
            };

            return View(vm);
        }
    }
}
