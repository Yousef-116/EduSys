using System;
using System.ComponentModel.DataAnnotations;

namespace MVC_Krestine.ViewModels;

public class RegisterAccountViewModel
{
    [Required]
    public string? UserName { get; set; }

    [Required]
    public string? Address { get; set; }

    [Required]
    [EmailAddress]
    public string? Email { get; set; }

    [Required]
    [DataType(DataType.Password)]
    public string? Password { get; set; }

    [Required]
    [Compare("Password", ErrorMessage = "Passwords do not match.")]
    [DataType(DataType.Password)]
    public string? ConfirmPassword { get; set; }

}
