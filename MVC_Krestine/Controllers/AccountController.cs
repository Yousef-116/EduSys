using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MVC_Krestine.Models;
using MVC_Krestine.ViewModels;

namespace MVC_Krestine.Controllers
{
    public class AccountController : Controller
    {

        private readonly UserManager<ApplicationUser> userManager;
        private readonly SignInManager<ApplicationUser> signInManager;

        public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
        }


        // GET: AccountController
        [HttpGet]
        public IActionResult Register()
        {
            //ApplicationUser user = new ApplicationUser();


            return View("Register");
        }

        [HttpPost]
        public async Task<IActionResult> SaveRegister(RegisterAccountViewModel model)
        {
            if (ModelState.IsValid)
            {

                ApplicationUser newUser = new ApplicationUser
                {
                    UserName = model.UserName,
                    Email = model.Email,
                    Address = model.Address,
                    PasswordHash = model.Password // Note: In real applications, use UserManager to hash passwords
                };

                var res = await userManager.CreateAsync(newUser, model.Password);

                if (res.Succeeded)
                {
                    // User created successfully
                    await signInManager.SignInAsync(newUser, isPersistent: false);

                    return RedirectToAction("Index", "Department");
                }
                else
                {
                    foreach (var error in res.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                    return View("Register", model);
                }

                // Here you would typically create the user and save to the database
                // For example:


                // Save newUser to the database (not implemented here)

                // return RedirectToAction("Index", "Home"); // Redirect after successful registration
            }

            // If we got this far, something failed; redisplay form
            return View("Register", model);
        }

        public IActionResult Login()
        {
            return View("Login");
        }
        [HttpPost]
        public async Task<IActionResult> SaveLogin(LoginUserViewModel userlogin)
        {
            if (ModelState.IsValid)
            {
                ApplicationUser user =
                    await userManager.FindByNameAsync(userlogin.UserName);

                if (user != null)
                {
                    bool found = await userManager.CheckPasswordAsync(user, userlogin.Password);
                    if (found)
                    {
                        await signInManager.SignInAsync(user, isPersistent: userlogin.RememberMe);
                        return RedirectToAction("Index", "Department");
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "Invalid password.");
                    }
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "User not found.");
                }



                // var result = await signInManager.PasswordSignInAsync(
                // userlogin.UserName, 
                // userlogin.Password, 
                // userlogin.RememberMe, 
                // lockoutOnFailure: false);

                // if (result.Succeeded)
                // {
                //     return RedirectToAction("Index", "Department");
                // }
                // else
                // {
                //     ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                // }
            }
            return View("Login", userlogin);
        }

        public async Task<IActionResult> Logout() // Make it async Task
        {
            await signInManager.SignOutAsync();
            return RedirectToAction("Login"); // Redirect to login page
        }
    }
}
