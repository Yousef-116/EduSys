// MVC_Krestine/Controllers/InstructorController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVC_Krestine.Models;
using MVC_Krestine.Repository;
using System;

namespace MVC_Krestine.Controllers
{
    [Authorize]
    public class InstructorController : Controller
    {
        private readonly IInstructorRepository _instructorRepository;
        private readonly IDepartmentRepository _departmentRepository;
        private readonly ICourseRepository _courseRepository;

        public InstructorController(
            IInstructorRepository instructorRepository,
            IDepartmentRepository departmentRepository,
            ICourseRepository courseRepository)
        {
            _instructorRepository = instructorRepository;
            _departmentRepository = departmentRepository;
            _courseRepository = courseRepository;
        }

        public IActionResult Index()
        {
            var instructors = _instructorRepository.GetAllWithDetails();
            return View("instructors", instructors);
        }

        [Authorize(Roles = "Manager,Admin")]
        public IActionResult AddInstructor()
        {
            PopulateDropdowns();
            return View("AddInstructor");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Manager,Admin")]
        public IActionResult SaveData(Instructor instructor)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _instructorRepository.Add(instructor);
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Error saving instructor: {ex.Message}");
                    LogError("SaveData", ex);
                }
            }
            else
            {
                LogValidationErrors();
            }

            PopulateDropdowns(instructor.DepartmentId, instructor.CourseId);
            return View("AddInstructor", instructor);
        }

        [Authorize(Roles = "Manager,Admin")]
        public IActionResult Edit(int id)
        {
            var instructor = _instructorRepository.GetById(id);

            if (instructor == null)
            {
                return NotFound();
            }

            PopulateDropdowns(instructor.DepartmentId, instructor.CourseId);
            return View("EditInstructor", instructor);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Manager,Admin")]
        public IActionResult SaveEdit(int id, Instructor instructor)
        {
            if (id != instructor.Id)
            {
                return BadRequest();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _instructorRepository.Update(instructor);
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    if (!_instructorRepository.InstructorExists(id))
                    {
                        return NotFound();
                    }

                    ModelState.AddModelError("", $"Error updating instructor: {ex.Message}");
                    LogError("SaveEdit", ex);
                }
            }
            else
            {
                LogValidationErrors();
            }

            PopulateDropdowns(instructor.DepartmentId, instructor.CourseId);
            return View("EditInstructor", instructor);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Manager,Admin")]
        public IActionResult Delete(int id)
        {
            var instructor = _instructorRepository.GetById(id);

            if (instructor == null)
            {
                return NotFound();
            }

            try
            {
                _instructorRepository.Delete(id);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error deleting instructor: {ex.Message}");
                LogError("Delete", ex);
                return RedirectToAction("Index");
            }
        }

        // Helper Methods
        private void PopulateDropdowns(int? departmentId = null, int? courseId = null)
        {
            ViewBag.Departments = new SelectList(
                _departmentRepository.GetAll(),
                "Id",
                "Name",
                departmentId
            );

            ViewBag.Courses = new SelectList(
                _courseRepository.GetAll(),
                "Id",
                "Title",
                courseId
            );
        }

        private void LogValidationErrors()
        {
            foreach (var modelStateKey in ModelState.Keys)
            {
                var modelStateVal = ModelState[modelStateKey];
                if (modelStateVal != null)
                {
                    foreach (var error in modelStateVal.Errors)
                    {
                        Console.WriteLine($"Validation Error - {modelStateKey}: {error.ErrorMessage}");
                    }
                }
            }
        }

        private void LogError(string methodName, Exception ex)
        {
            Console.WriteLine($"Error in {methodName}: {ex.Message}");
            Console.WriteLine($"Stack Trace: {ex.StackTrace}");


            // _logger.LogError(ex, "Error in {MethodName}", methodName);
        }
    }
}