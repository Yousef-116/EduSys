using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_Krestine.Models;
using MVC_Krestine.ViewModels;

namespace MVC_Krestine.Controllers
{
    [Authorize(Roles = "Admin")]
    public class RoleController : Controller
    {
        private readonly RoleManager<IdentityRole> roleManager;

        private readonly UserManager<ApplicationUser> userManager;

        public RoleController(RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager)
        {
            this.roleManager = roleManager;
            this.userManager = userManager;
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

        // // GET: Account/UserList
        // public async Task<IActionResult> UserList()
        // {
        //     var users = userManager.Users.ToList();
        //     var allRoles = roleManager.Roles.Select(r => r.Name).ToList();
        //     var model = new List<UserRoleSelectionViewModel>();

        //     foreach (var user in users)
        //     {
        //         var userRoles = await userManager.GetRolesAsync(user);
        //         model.Add(new UserRoleSelectionViewModel
        //         {
        //             UserId = user.Id,
        //             UserName = user.UserName,
        //             Email = user.Email,
        //             SelectedRole = userRoles.FirstOrDefault(), // Assumes one role per user
        //             AllRoles = allRoles
        //         });
        //     }

        //     return View(model);
        // }
        [HttpGet]
        public async Task<IActionResult> UserList()
        {
            var users = userManager.Users.ToList();

            // Get all roles EXCEPT "Admin"
            var roles = roleManager.Roles
                //.Where(r => r.Name != "Admin")  // ← Only change here
                .Select(r => r.Name)
                .ToList();

            var model = new List<UserRoleSelectionViewModel>();

            foreach (var user in users)
            {
                var userRoles = await userManager.GetRolesAsync(user);

                model.Add(new UserRoleSelectionViewModel
                {
                    UserId = user.Id,
                    UserName = user.UserName!,
                    Email = user.Email!,
                    AllRoles = roles!,
                    SelectedRole = userRoles.FirstOrDefault()!
                });
            }

            return View(model);
        }


        // POST: Account/UpdateUserRoles
        [HttpPost]
        public async Task<IActionResult> UpdateUserRole(UserRoleSelectionViewModel model)
        {
            // Prevent anyone from assigning "Admin" role
            // if (model.SelectedRole == "Admin")  // ← Add this check
            // {
            //     TempData["error"] = "Admin role cannot be assigned through this interface.";
            //     return RedirectToAction("UserList");
            // }

            ApplicationUser? user = await userManager.FindByIdAsync(model.UserId!);
            if (user == null)
                return NotFound();

            var currentRoles = await userManager.GetRolesAsync(user);
            var currentRole = currentRoles.FirstOrDefault();

            // No change? do nothing
            if (currentRole == model.SelectedRole)
                return RedirectToAction("UserList");

            // Remove old role (if exists and it's not "Admin")
            if (currentRole != null && currentRole != "Admin")  // ← Don't remove Admin role
            {
                await userManager.RemoveFromRoleAsync(user, currentRole);
            }

            // Add new role (if selected)
            if (!string.IsNullOrEmpty(model.SelectedRole))
                await userManager.AddToRoleAsync(user, model.SelectedRole);

            TempData["success"] = $"Role updated for {user.UserName}";
            return RedirectToAction("UserList");
        }
    }
}
