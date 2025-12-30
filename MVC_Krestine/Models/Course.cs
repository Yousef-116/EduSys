using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MVC_Krestine.Models;

public class Course
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Title is required")]
    [MaxLength(50, ErrorMessage = "Title cannot exceed 50 characters")]
    public string? Title { get; set; }

    [Required(ErrorMessage = "Degree is required")]
    [Range(50, 200, ErrorMessage = "Degree must be between 50 and 200")]
    public int Degree { get; set; }

    [Required(ErrorMessage = "Minimum Degree is required")]
    [MinDegree()]
    public int MinDegree { get; set; }

    [Required(ErrorMessage = "Hours are required")]
    [Range(1, 20, ErrorMessage = "Hours must be between 1 and 20")]
    public int Hours { get; set; }

    // --------------------------- Key Relations --------------------------
    //[ForeignKey("Department")]
    [Required(ErrorMessage = "Please select a department")]
    public int? DepartmentId { get; set; }
    public Department? Department { get; set; }
}
