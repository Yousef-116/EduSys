using System;

namespace MVC_Krestine.ViewModels;

public class UserRoleSelectionViewModel
{
    public string? UserId { get; set; }
    public string? UserName { get; set; }
    public string? Email { get; set; }
    public string? SelectedRole { get; set; }
    public List<string> AllRoles { get; set; } = new List<string>();
}
