using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using MVC_Krestine.Models;
using MVC_Krestine.Repository;

namespace MVC_Krestine.Controllers
{
    //[Authorize(Roles = "Instructor,Trainee,Manager,Admin")]
    [Authorize]
    public class TraineeController : Controller
    {
        private readonly ITraineeRepository traineeReprository;
        private readonly IDepartmentRepository departmentRepository;

        public TraineeController(ITraineeRepository _traineeReprository, IDepartmentRepository _departmentRepository)
        {
            traineeReprository = _traineeReprository;
            departmentRepository = _departmentRepository;
        }
        //[Authorize(Roles = "Instructor,Trainee,Manager,Admin")]
        [Authorize]
        public IActionResult Index()
        {
            var trainees = traineeReprository.GetAll();
            return View("Trainees", trainees);
        }

        [Authorize(Roles = "Instructor,Trainee,Manager,Admin")]
        public IActionResult Details(int id)
        {
            var traineeDetails = traineeReprository.GetDetails(id);
            if (traineeDetails == null)
            {
                return NotFound();
            }
            return View("TraineeDetails", traineeDetails);
        }

        public IActionResult NoSpaces(string name)
        {
            var exists = name.Contains(" ");
            if (exists)
            {
                return Json(false);
            }
            return Json(true);
        }

        [Authorize(Roles = "Manager,Admin")]
        public IActionResult AddTrainee()
        {
            ViewBag.Departments = new SelectList(
             departmentRepository.GetAll(),
             "Id",
             "Name"
         );

            return View("AddTrainee");
        }

        [Authorize(Roles = "Manager,Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveData(Trainee trainee)
        {
            if (ModelState.IsValid)
            {
                traineeReprository.Add(trainee);
                traineeReprository.Save();

                return RedirectToAction("Index");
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
                            Console.WriteLine(error.ErrorMessage);
                        }
                    }
                }
            }


            ViewBag.Departments = new SelectList(
                departmentRepository.GetAll(),
                "Id",
                "Name",
                trainee?.DepartmentId
            );

            return View("AddTrainee", trainee);
        }

        [Authorize(Roles = "Manager,Admin")]
        public IActionResult Edite(int id)
        {
            var trainee = traineeReprository.GetById(id);
            if (trainee == null)
                return NotFound();

            ViewBag.Departments = new SelectList(
             departmentRepository.GetAll(),
             "Id",
             "Name"
         );
            return View("EditeTrainne", trainee);
        }

        [Authorize(Roles = "Manager,Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveEdite(int id, Trainee trainee)
        {
            if (ModelState.IsValid)
            {
                traineeReprository.Update(trainee);
                traineeReprository.Save();
                return RedirectToAction("Index");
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
                            Console.WriteLine("**************" + error.ErrorMessage);
                        }
                    }

                }
            }

            ViewBag.Departments = new SelectList(
                departmentRepository.GetAll(),
                "Id",
                "Name",
                trainee?.DepartmentId
            );

            return View("EditeTrainne", trainee);
        }

        [Authorize(Roles = "Manager,Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {

            traineeReprository.Delete(id);
            traineeReprository.Save();
            return RedirectToAction("Index");
        }

    }

}
