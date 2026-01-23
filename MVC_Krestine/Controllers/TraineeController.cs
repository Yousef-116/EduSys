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
        private readonly ITraineeRepository traineeRepository;
        private readonly IDepartmentRepository departmentRepository;

        public TraineeController(ITraineeRepository _traineeRepository, IDepartmentRepository _departmentRepository)
        {
            traineeRepository = _traineeRepository;
            departmentRepository = _departmentRepository;
        }
        //[Authorize(Roles = "Instructor,Trainee,Manager,Admin")]
        [Authorize]
        public IActionResult Index()
        {
            var trainees = traineeRepository.GetAll();
            return View("Trainees", trainees);
        }

        [Authorize(Roles = "Instructor,Trainee,Manager,Admin")]
        public IActionResult Details(int id)
        {
            var traineeDetails = traineeRepository.GetDetails(id);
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
                traineeRepository.Add(trainee);
                traineeRepository.Save();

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
        public IActionResult Edit(int id)
        {
            var trainee = traineeRepository.GetById(id);
            if (trainee == null)
                return NotFound();

            ViewBag.Departments = new SelectList(
             departmentRepository.GetAll(),
             "Id",
             "Name"
         );
            return View("EditTrainee", trainee);
        }

        [Authorize(Roles = "Manager,Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveEdit(int id, Trainee trainee)
        {
            if (ModelState.IsValid)
            {
                traineeRepository.Update(trainee);
                traineeRepository.Save();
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

            return View("EditTrainee", trainee);
        }

        [Authorize(Roles = "Manager,Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {

            traineeRepository.Delete(id);
            traineeRepository.Save();
            return RedirectToAction("Index");
        }

    }

}
