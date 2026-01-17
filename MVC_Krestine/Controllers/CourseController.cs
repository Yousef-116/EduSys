using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MVC_Krestine.Models;
using MVC_Krestine.Repository;

namespace MVC_Krestine.Controllers
{
    //[Authorize(Roles = "Instructor,Trainee,Manager,Admin")]
    [Authorize]
    public class CourseController : Controller
    {
        private readonly ICourseRepository courseRepository;
        private readonly IDepartmentRepository departmentRepository;

        public CourseController(ICourseRepository _courseRepository, IDepartmentRepository _departmentRepository, ItiContext db)
        {
            courseRepository = _courseRepository;
            departmentRepository = _departmentRepository;
        }

        //[Authorize(Roles = "Instructor,Trainee,Manager,Admin")]
        [Authorize]
        public ActionResult Index()
        {
            return View("Courses", courseRepository.GetAll());
        }

        [Authorize(Roles = "Manager,Admin")]
        public IActionResult AddCourse()
        {
            ViewBag.Departments = new SelectList(
                departmentRepository.GetAll(),
                "Id",
                "Name"
            );
            return View("AddCourse");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Manager,Admin")]
        public IActionResult SaveData(Course course)
        {
            if (ModelState.IsValid)
            {
                // Your logic to save to Database goes here
                courseRepository.Add(course);
                courseRepository.Save();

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
                departmentRepository.GetAll(),
                "Id",
                "Name"
            );
            return View("AddCourse", course);
        }

        // GET: Department/Edit/5
        [Authorize(Roles = "Manager,Admin")]
        public IActionResult EditCourse(int id)
        {
            var course = courseRepository.GetById(id);
            ViewBag.Departments = new SelectList(
            departmentRepository.GetAll(),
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
        [Authorize(Roles = "Manager,Admin")]
        public IActionResult UpdateData(Course course)
        {
            if (ModelState.IsValid)
            {
                // Your logic to update the Database goes here
                courseRepository.Update(course);
                courseRepository.Save();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Departments = new SelectList(
                courseRepository.GetAll(),
                "Id",
                "Name"
            );
            return View("EditeCourse", course);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Manager,Admin")]
        public IActionResult Delete(int id)
        {
            courseRepository.Delete(id);
            courseRepository.Save();
            return RedirectToAction("Index");
        }

    }
}
