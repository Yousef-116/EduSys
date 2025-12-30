using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MVC_Krestine.Models;

public class Instructor
{
    public int Id { get; set; }

    [Required]
    [MaxLength(25, ErrorMessage = "Name cannot exceed 25 characters")]
    [MinLength(3, ErrorMessage = "Name must be at least 3 characters long")]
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

    [Required(ErrorMessage = "Salary is required")]
    [Range(5000, 1000000, ErrorMessage = "Salary must be between 5000 and 1000000")]
    public int Salary { get; set; }

    // --------------------------- Key Relations --------------------------
    //[ForeignKey("Department")]
    [Required(ErrorMessage = "Please select a department")]
    public int? DepartmentId { get; set; }
    public Department? Department { get; set; }

    //[ForeignKey("Course")]
    [Required(ErrorMessage = "Please select a course")]
    public int? CourseId { get; set; }
    public Course? Course { get; set; }
}
