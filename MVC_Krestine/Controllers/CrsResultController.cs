using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVC_Krestine.Models;

namespace MVC_Krestine.Controllers
{
    [Authorize]
    public class CrsResultController : Controller
    {
        private readonly ItiContext _db; // Replace ItiContext with your actual DbContext name

        public CrsResultController(ItiContext db)
        {
            _db = db;
        }

        // GET: Course/AddResult
        // Optional: Pass traineeId to pre-select it
        public IActionResult AddResult(int? traineeId)
        {
            // Populate Dropdowns
            //ViewBag.Trainees = new SelectList(_db.Trainees.OrderBy(t => t.Name), "Id", "Name", traineeId);
            ViewBag.Courses = new SelectList(_db.Courses.OrderBy(c => c.Title), "Id", "Title");

            // If a traineeId was passed, create a ViewModel with it pre-selected
            //var model = new AddCrsResultViewModel { TraineeId = traineeId ?? 0 };
            ViewBag.TraineeName = traineeId != null ? _db.Trainees.Find(traineeId)?.Name : "Select Trainee";

            return View("AddResult", new CrsResult { TraineeId = traineeId ?? 0 });
        }

        // POST: Course/SaveResult
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveResult(CrsResult model)
        {
            if (ModelState.IsValid)
            {

                _db.CrsResults.Add(model);
                _db.SaveChanges();

                // Redirect back to the Trainee Details page
                return RedirectToAction("Details", "Trainee", new { id = model.TraineeId });
            }

            ViewBag.Courses = new SelectList(_db.Courses.OrderBy(c => c.Title), "Id", "Title", model.CourseId);
            ViewBag.TraineeName = _db.Trainees.Find(model.TraineeId)?.Name ?? "Select Trainee";
            return View("AddResult", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteResult(int id)
        {
            var result = _db.CrsResults.Find(id);
            if (result == null) return NotFound();

            int traineeId = (int)result.TraineeId!; // Save ID to redirect back to the right profile

            _db.CrsResults.Remove(result);
            _db.SaveChanges();

            return RedirectToAction("Details", "Trainee", new { id = traineeId });
        }
    }
}
