// MVC_Krestine/Controllers/CrsResultController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVC_Krestine.Models;
using MVC_Krestine.Repository;
using System;

namespace MVC_Krestine.Controllers
{
    [Authorize]
    public class CrsResultController : Controller
    {
        private readonly ICrsResultRepository _crsResultRepository;
        private readonly ITraineeRepository _traineeRepository; // Optional, if you have it
        private readonly ICourseRepository _courseRepository;   // Optional, if you have it

        public CrsResultController(
            ICrsResultRepository crsResultRepository,
            ITraineeRepository traineeRepository = null,  // Make optional if not created yet
            ICourseRepository courseRepository = null)    // Make optional if not created yet
        {
            _crsResultRepository = crsResultRepository;
            _traineeRepository = traineeRepository;
            _courseRepository = courseRepository;
        }

        // GET: CrsResult/AddResult
        public IActionResult AddResult(int? traineeId)
        {
            try
            {
                PopulateDropdowns(traineeId);

                var traineeName = traineeId != null
                    ? _crsResultRepository.GetTraineeById(traineeId)?.Name
                    : "Select Trainee";

                ViewBag.TraineeName = traineeName;

                return View("AddResult", new CrsResult { TraineeId = (int)traineeId });
            }
            catch (Exception ex)
            {
                LogError("AddResult", ex);
                TempData["ErrorMessage"] = "Error loading the add result page.";
                return RedirectToAction("Index", "Home");
            }
        }

        // POST: CrsResult/SaveResult
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveResult(CrsResult model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Additional validation
                    if (model.CourseId == null || model.CourseId == 0)
                    {
                        ModelState.AddModelError("CourseId", "Please select a course.");
                    }
                    else if (model.TraineeId == null || model.TraineeId == 0)
                    {
                        ModelState.AddModelError("TraineeId", "Trainee is required.");
                    }
                    else
                    {
                        var crsResult = _crsResultRepository.Add(model);
                        TempData["SuccessMessage"] = "Result added successfully!";
                        return RedirectToAction("Details", "Trainee", new { id = model.TraineeId });
                    }
                }
                catch (Exception ex)
                {
                    LogError("SaveResult", ex);
                    ModelState.AddModelError("", $"Error saving result: {ex.Message}");
                }
            }
            else
            {
                LogValidationErrors();
            }

            // If we get here, something went wrong - repopulate dropdowns
            PopulateDropdowns(model.TraineeId, model.CourseId);

            var traineeName = model.TraineeId != null
                ? _crsResultRepository.GetTraineeById(model.TraineeId)?.Name
                : "Select Trainee";

            ViewBag.TraineeName = traineeName;

            return View("AddResult", model);
        }

        // Alternative: Add with ViewModel for better validation
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Instructor,Manager,Admin")] // Add authorization as needed
        public IActionResult DeleteResult(int id)
        {
            try
            {
                var result = _crsResultRepository.GetById(id);
                if (result == null)
                {
                    TempData["ErrorMessage"] = "Result not found.";
                    return RedirectToAction("Index", "Home");
                }

                var traineeId = result.TraineeId;
                _crsResultRepository.Delete(id);

                TempData["SuccessMessage"] = "Result deleted successfully!";
                return RedirectToAction("Details", "Trainee", new { id = traineeId });
            }
            catch (Exception ex)
            {
                LogError("DeleteResult", ex);
                TempData["ErrorMessage"] = "Error deleting result.";
                return RedirectToAction("Index", "Home");
            }
        }

        // Helper Methods
        private void PopulateDropdowns(int? traineeId = null, int? courseId = null)
        {
            try
            {
                // Using repository method to get courses
                var courses = _crsResultRepository.GetAllCourses();
                ViewBag.Courses = new SelectList(courses, "Id", "Title", courseId);

                // If you have a TraineeRepository, use it here
                // var trainees = _traineeRepository.GetAll();
                // ViewBag.Trainees = new SelectList(trainees, "Id", "Name", traineeId);
            }
            catch (Exception ex)
            {
                LogError("PopulateDropdowns", ex);
                ViewBag.Courses = new SelectList(Enumerable.Empty<SelectListItem>());
                // ViewBag.Trainees = new SelectList(Enumerable.Empty<SelectListItem>());
            }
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
            // Consider using a proper logging framework like Serilog or ILogger
        }
    }
}