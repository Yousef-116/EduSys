using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MVC_Krestine.Models;
using MVC_Krestine.ViewModels;
using Microsoft.AspNetCore.Http; // Make sure this is included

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
            return View("Register");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveRegister(RegisterAccountViewModel model)
        {
            if (ModelState.IsValid)
            {
                ApplicationUser newUser = new ApplicationUser
                {
                    UserName = model.UserName,
                    Email = model.Email,
                    Address = model.Address
                    // Note: PasswordHash is handled automatically by CreateAsync(user, password)
                };

                var res = await userManager.CreateAsync(newUser, model.Password!);

                if (res.Succeeded)
                {
                    // 1. REMOVED: await signInManager.SignInAsync(newUser, isPersistent: false);

                    // 2. CHANGED: Redirect to Login instead of Department Index
                    return RedirectToAction("Login");
                }
                else
                {
                    foreach (var error in res.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                    return View("Register", model);
                }
            }

            return View("Register", model);
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View("Login");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> _1SaveLogin(LoginUserViewModel userlogin)
        {
            if (ModelState.IsValid)
            {

                ApplicationUser? user =
                    await userManager.FindByNameAsync(userName: userlogin.UserName!);


                if (user != null)
                {
                    bool found = await userManager.CheckPasswordAsync(user, userlogin.Password!);
                    if (found)
                    {
                        List<Claim> userClaims = new List<Claim>
                        {
                            //new Claim(ClaimTypes.Name, user.UserName),
                            //new Claim(ClaimTypes.Email, user.Email ?? ""),
                            new Claim("UserAddress", user.Address ?? "")
                        };

                        //await signInManager.SignInAsync(user, isPersistent: userlogin.RememberMe);
                        await signInManager.SignInWithClaimsAsync(user, isPersistent: userlogin.RememberMe, userClaims);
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

            }
            return View("Login", userlogin);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveLogin(LoginUserViewModel userlogin)
        {
            if (ModelState.IsValid)
            {

                ApplicationUser? user = await userManager.FindByNameAsync(userlogin.UserName!);


                if (user != null)
                {
                    bool found = await userManager.CheckPasswordAsync(user, userlogin.Password!);
                    if (found)
                    {
                        // Generate a unique tab identifier
                        string tabIdentifier = Guid.NewGuid().ToString();

                        List<Claim> userClaims = new List<Claim>
                {
                    new Claim("UserAddress", user.Address ?? ""),
                    new Claim("TabIdentifier", tabIdentifier) // Add tab identifier
                };

                        await signInManager.SignInWithClaimsAsync(user,
                            isPersistent: userlogin.RememberMe,
                            userClaims);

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
            }
            return View("Login", userlogin);
        }
        public async Task<IActionResult> _1Logout() // Make it async Task
        {
            await signInManager.SignOutAsync();
            return RedirectToAction("Login"); // Redirect to login page
        }
        public async Task<IActionResult> Logout()
        {
            // Clear session
            HttpContext.Session.Clear();
            await signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }
    }
}
