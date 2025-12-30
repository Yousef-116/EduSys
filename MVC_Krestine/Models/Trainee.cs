using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;

namespace MVC_Krestine.Models;

public class Trainee
{
    public int Id { get; set; }

    [DisplayName("Trainee Name")]
    [Required(ErrorMessage = "Name is required")]
    [MaxLength(25, ErrorMessage = "Name cannot exceed 25 characters")]
    [MinLength(3, ErrorMessage = "Name must be at least 3 characters long")]
    [Remote(action: "NoSpaces", controller: "Trainee", ErrorMessage = "Trainee name cannot contain spaces")]
    [UniqueValue(ErrorMessage = "This name is already taken!")]
    public string? Name { get; set; }

    [DisplayName("Image URL")]
    [Required(ErrorMessage = "Image URL is required")]
    [RegularExpression(@"^\w+\.(jpg|gif|png)$",
    ErrorMessage = "Please enter a valid image name (jpg, gif, png)")]

    public string? ImageUrl { get; set; }
    [Required(ErrorMessage = "Address is required")]
    [MaxLength(100, ErrorMessage = "Address cannot exceed 100 characters")]
    [MinLength(3, ErrorMessage = "Address must be at least 3 characters long")]
    public string? Address { get; set; }

    [Required(ErrorMessage = "Grade is required")]
    [Range(1, 10, ErrorMessage = "Grade must be between 1 and 10")]
    public int? Grade { get; set; }

    // --------------------------- Key Relations --------------------------
    [Required(ErrorMessage = "Please select a department")]
    public int? DepartmentId { get; set; }
    public Department? Department { get; set; }

    // [DisplayName("Department")]
    // [ForeignKey("Department")]
    // [Required(ErrorMessage = "Please select a department")]
    // public int? DepartmentId { get; set; }

    // public Department Department { get; set; }

}
