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
        public IActionResult AddDept()
        {
            return View("AddDept");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveData(Department dept)
        {
            if (ModelState.IsValid)
            {
                // Your logic to save to Database goes here
                _db.Departments.Add(dept);
                _db.SaveChanges();

                return RedirectToAction(nameof(Index));
            }
            return View("AddDept", dept);
        }

        // GET: Department/Edit/5
        public IActionResult EditDept(int id)
        {
            var dept = _db.Departments.FirstOrDefault(d => d.Id == id);
            if (dept == null)
            {
                return NotFound();
            }
            return View("EditeDept", dept);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateDept(Department dept)
        {
            if (ModelState.IsValid)
            {
                // Your logic to update the Database goes here
                _db.Departments.Update(dept);
                _db.SaveChanges();

                return RedirectToAction(nameof(Index));
            }
            return View("EditeDept", dept);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var dept = _db.Departments.Find(id);

            if (dept == null)
                return NotFound();

            _db.Departments.Remove(dept);
            _db.SaveChanges();

            return RedirectToAction("Index");
        }


    }
}