using System;
using Microsoft.AspNetCore.Identity;

namespace MVC_Krestine.Models;

public class ApplicationUser : IdentityUser
{
    public string? FullName { get; set; }
    public string? Address { get; set; }

}
