using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MVC_Krestine.Models;
using MVC_Krestine.Repository;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;

namespace MVC_Krestine.Controllers
{
    [Authorize]
    public class DepartmentController : Controller
    {
        //        private readonly ItiContext _db;
        private readonly IDepartmentRepository departmentRepository;

        public DepartmentController(IDepartmentRepository DR)
        {
            departmentRepository = DR;
        }

        // GET: Department

        public IActionResult Index()
        {
            //Claim claim = User.Claims.FirstOrDefault(c => c.Type == "UserAddress");
            //System.Console.WriteLine("User Address from Claim: " + claim?.Value);
            // In a real app: return View(_context.Departments.ToList());
            return View("Departments", departmentRepository.GetAll());
        }

        public IActionResult GetCoursesByDeptId(int DeptId)
        {
            var courses = departmentRepository.GetCourses(DeptId);
            return Json(courses);
        }

        // GET: Department/Details/5
        public IActionResult Details(int id)
        {
            var dept = departmentRepository.GetById(id);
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
                departmentRepository.Add(dept);
                departmentRepository.Save();
                return RedirectToAction(nameof(Index));
            }
            return View("AddDept", dept);
        }

        // GET: Department/Edit/5
        public IActionResult EditDept(int id)
        {
            var dept = departmentRepository.GetById(id);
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
                departmentRepository.Update(dept);
                departmentRepository.Save();
                return RedirectToAction(nameof(Index));
            }
            return View("EditeDept", dept);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            departmentRepository.Delete(id);
            departmentRepository.Save();
            return RedirectToAction("Index");
        }


    }
}