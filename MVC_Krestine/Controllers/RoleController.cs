using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MVC_Krestine.ViewModels;

namespace MVC_Krestine.Controllers
{
    [Authorize(Roles = "Admin")]
    public class RoleController : Controller
    {
        private readonly RoleManager<IdentityRole> roleManager;
        public RoleController(RoleManager<IdentityRole> roleManager)
        {
            this.roleManager = roleManager;
        }
        // GET: RoleController
        public ActionResult Index()
        {
            return View();
        }

        public IActionResult AddRole()
        {
            return View("AddRole");
        }

        [HttpPost]
        public async Task<IActionResult> SaveRole(RoleViewModel roleVM)
        {
            if (ModelState.IsValid)
            {
                // Your logic to save role to Database goes here
                IdentityRole newRole = new IdentityRole
                {
                    Name = roleVM.RoleName
                };
                var res = await roleManager.CreateAsync(newRole);
                if (res.Succeeded)
                {
                    // Role created successfully
                    ViewBag.success = "Role created successfully";
                    return RedirectToAction("AddRole");
                }
                else
                {
                    foreach (var error in res.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                    return View("AddRole", roleVM);
                }
                //return RedirectToAction("Index", "Account");
            }
            return View("AddRole", roleVM);
        }




    }
}
