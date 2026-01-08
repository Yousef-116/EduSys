using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MVC_Krestine.Models;

namespace MVC_Krestine.Controllers
{
    [Authorize]
    public class CourseController : Controller
    {
        // GET: CourseController
        private readonly ItiContext _db;

        public CourseController(ItiContext db)
        {
            _db = db;
        }

        public ActionResult Index()
        {
            return View("Courses", _db.Courses.Include(c => c.Department).ToList());
        }

        public IActionResult AddCourse()
        {
            ViewBag.Departments = new SelectList(
                _db.Departments,
                "Id",
                "Name"
            );
            return View("AddCourse");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveData(Course course)
        {
            if (ModelState.IsValid)
            {
                // Your logic to save to Database goes here
                _db.Courses.Add(course);
                _db.SaveChanges();

                return RedirectToAction(nameof(Index));
            }
            else
            {
                foreach (var modelStateKey in ModelState.Keys)
                {
                    var modelStateVal = ModelState[modelStateKey];
                    if (modelStateVal != null)
                    {
                        foreach (var error in modelStateVal.Errors)
                        {
                            System.Console.WriteLine($"--------ModelState Error for {modelStateKey}: {error.ErrorMessage}");
                        }
                    }
                }

            }

            ViewBag.Departments = new SelectList(
                _db.Departments,
                "Id",
                "Name"
            );
            return View("AddCourse", course);
        }

        // GET: Department/Edit/5
        public IActionResult EditCourse(int id)
        {
            var course = _db.Courses.FirstOrDefault(d => d.Id == id);
            ViewBag.Departments = new SelectList(
            _db.Departments,
            "Id",
            "Name"
        );
            if (course == null)
            {
                return NotFound();
            }
            return View("EditeCourse", course);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateData(Course course)
        {
            if (ModelState.IsValid)
            {
                // Your logic to update the Database goes here
                _db.Courses.Update(course);
                _db.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Departments = new SelectList(
                _db.Departments,
                "Id",
                "Name"
            );
            return View("EditeCourse", course);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var course = _db.Courses.Find(id);

            if (course == null)
                return NotFound();

            _db.Courses.Remove(course);
            _db.SaveChanges();

            return RedirectToAction("Index");
        }




    }
}
