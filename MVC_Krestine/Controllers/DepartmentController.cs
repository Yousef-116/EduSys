using Microsoft.AspNetCore.Mvc;
using MVC_Krestine.Models;
using System.Collections.Generic;
using System.Linq;

namespace MVC_Krestine.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly ItiContext _db;

        public DepartmentController(ItiContext db)
        {
            _db = db;
        }

        // GET: Department
        public IActionResult Index()
        {
            // In a real app: return View(_context.Departments.ToList());
            return View("Departments", _db.Departments.ToList());
        }

        // GET: Department/Details/5
        public IActionResult Details(int id)
        {
            var dept = _db.Departments.FirstOrDefault(d => d.Id == id);
            if (dept == null)
            {
                return NotFound();
            }
            return View(dept);
        }

        // GET: Department/Create
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Department department)
        {
            if (ModelState.IsValid)
            {
                // Logic to save to DB
                _db.Departments.Add(department);
                return RedirectToAction(nameof(Index));
            }
            return View(department);
        }
    }
}